using LibraryApi.Data;
using LibraryApi.Domain;
using LibraryApi.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("copies")]
[Route("exemplars")]
[Route("egzemplarze")]
public class CopiesController : ControllerBase
{
    private readonly LibraryDbContext _db;

    public CopiesController(LibraryDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CopyDto>>> GetAll([FromQuery] int? bookId)
    {
        int? bid = bookId;
        if (!bid.HasValue && Request.Query.TryGetValue("book_id", out var raw) && int.TryParse(raw.FirstOrDefault(), out var parsed))
            bid = parsed;

        IQueryable<Copy> query = _db.Copies
            .Include(c => c.Book)!
            .ThenInclude(b => b.Author);

        if (bid.HasValue)
            query = query.Where(c => c.BookId == bid.Value);

        var copies = await query
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync();

        return Ok(copies.Select(c => c.ToDto()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CopyDto>> GetById(int id)
    {
        var copy = await _db.Copies
            .AsNoTracking()
            .Include(c => c.Book)!
            .ThenInclude(b => b.Author)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (copy is null) return NotFound();
        return Ok(copy.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<CopyDto>> Create([FromBody] CopyUpsertRequest request)
    {
        var bookExists = await _db.Books.AnyAsync(b => b.Id == request.BookId);
        if (!bookExists)
            return BadRequest(new { message = "Book does not exist.", bookId = request.BookId });

        var copy = new Copy { BookId = request.BookId };
        _db.Copies.Add(copy);
        await _db.SaveChangesAsync();

        var created = await _db.Copies
            .AsNoTracking()
            .Include(c => c.Book)!
            .ThenInclude(b => b.Author)
            .FirstAsync(c => c.Id == copy.Id);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CopyUpsertRequest request)
    {
        var copy = await _db.Copies.FirstOrDefaultAsync(c => c.Id == id);
        if (copy is null) return NotFound();

        var bookExists = await _db.Books.AnyAsync(b => b.Id == request.BookId);
        if (!bookExists)
            return BadRequest(new { message = "Book does not exist.", bookId = request.BookId });

        copy.BookId = request.BookId;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var copy = await _db.Copies.FirstOrDefaultAsync(c => c.Id == id);
        if (copy is null) return NotFound();

        _db.Copies.Remove(copy);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
