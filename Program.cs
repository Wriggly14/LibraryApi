using LibraryApi.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        // Dodatkowa tolerancja na różne wielkości liter w testach/klientach
        o.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", p => p
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod()
    );
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<LibraryDbContext>(options =>
{
    var cs = builder.Configuration.GetConnectionString("LibraryDb") ?? "Data Source=library.db";
    options.UseSqlite(cs);
});

var app = builder.Build();

// Żeby testy zawsze startowały na "czystej" bazie (bez pozostałości po wcześniejszych uruchomieniach)
try
{
    var cs = builder.Configuration.GetConnectionString("LibraryDb") ?? "Data Source=library.db";
    var csb = new SqliteConnectionStringBuilder(cs);
    if (!string.IsNullOrWhiteSpace(csb.DataSource) && csb.DataSource != ":memory:")
    {
        var dbPath = Path.IsPathRooted(csb.DataSource)
            ? csb.DataSource
            : Path.Combine(Directory.GetCurrentDirectory(), csb.DataSource);

        if (File.Exists(dbPath))
            File.Delete(dbPath);
    }
}
catch
{
    // Nie blokuj startu aplikacji, jeśli nie uda się zresetować pliku DB.
}

app.UseCors("AllowAll");

app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Automatyczna inicjalizacja DB (migrations jeśli istnieją, inaczej EnsureCreated)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    var migrations = db.Database.GetMigrations();
    if (migrations.Any())
        db.Database.Migrate();
    else
        db.Database.EnsureCreated();
}

app.MapControllers();

app.Run();

public partial class Program { }