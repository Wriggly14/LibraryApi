using LibraryApi.Data;
using LibraryApi.Domain;
using LibraryApi.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("authors")]
public class AuthorsController : ControllerBase
{
    private readonly LibraryDbContext _db;

    public AuthorsController(LibraryDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAll()
    {
        var authors = await _db.Authors
            .AsNoTracking()
            .OrderBy(a => a.Id)
            .Select(a => new AuthorDto(a.Id, a.FirstName, a.LastName))
            .ToListAsync();

        return Ok(authors);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorDto>> GetById(int id)
    {
        var author = await _db.Authors.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        if (author is null) return NotFound();

        return Ok(author.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<AuthorDto>> Create([FromBody] AuthorUpsertRequest request)
    {
        var first = (request.FirstName ?? string.Empty).Trim();
        var last = (request.LastName ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(last))
            return BadRequest(new { message = "first_name and last_name are required." });

        var author = new Author
        {
            FirstName = first,
            LastName = last
        };

        _db.Authors.Add(author);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = author.Id }, author.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] AuthorUpsertRequest request)
    {
        var author = await _db.Authors.FirstOrDefaultAsync(a => a.Id == id);
        if (author is null) return NotFound();

        var first = (request.FirstName ?? string.Empty).Trim();
        var last = (request.LastName ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(last))
            return BadRequest(new { message = "first_name and last_name are required." });

        author.FirstName = first;
        author.LastName = last;

        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var author = await _db.Authors.FirstOrDefaultAsync(a => a.Id == id);
        if (author is null) return NotFound();

        _db.Authors.Remove(author);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
