using LibraryApi.Data;
using LibraryApi.Domain;
using LibraryApi.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("books")]
public class BooksController : ControllerBase
{
    private readonly LibraryDbContext _db;

    public BooksController(LibraryDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetAll([FromQuery] int? authorId)
    {
        // Obsługa alternatywnej nazwy parametru query (author_id)
        int? aid = authorId;
        if (!aid.HasValue && Request.Query.TryGetValue("author_id", out var raw) && int.TryParse(raw.FirstOrDefault(), out var parsed))
            aid = parsed;

        IQueryable<Book> query = _db.Books.Include(b => b.Author);
        if (aid.HasValue)
            query = query.Where(b => b.AuthorId == aid.Value);

        var books = await query
            .AsNoTracking()
            .OrderBy(b => b.Id)
            .ToListAsync();

        return Ok(books.Select(b => b.ToDto()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto>> GetById(int id)
    {
        var book = await _db.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book is null) return NotFound();
        return Ok(book.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<BookDto>> Create([FromBody] BookUpsertRequest request)
    {
        var title = (request.Title ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(title))
            return BadRequest(new { message = "title is required." });

        var authorExists = await _db.Authors.AnyAsync(a => a.Id == request.AuthorId);
        if (!authorExists)
            return BadRequest(new { message = "Author does not exist.", authorId = request.AuthorId });

        var book = new Book
        {
            Title = title,
            Year = request.Year,
            AuthorId = request.AuthorId
        };

        _db.Books.Add(book);
        await _db.SaveChangesAsync();

        var created = await _db.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .FirstAsync(b => b.Id == book.Id);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] BookUpsertRequest request)
    {
        var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (book is null) return NotFound();

        var title = (request.Title ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(title))
            return BadRequest(new { message = "title is required." });

        var authorExists = await _db.Authors.AnyAsync(a => a.Id == request.AuthorId);
        if (!authorExists)
            return BadRequest(new { message = "Author does not exist.", authorId = request.AuthorId });

        book.Title = title;
        book.Year = request.Year;
        book.AuthorId = request.AuthorId;

        await _db.SaveChangesAsync();

        return NoContent();
}

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (book is null) return NotFound();

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
