using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class SnippetController : ControllerBase
{
    private readonly SnippetDbContext _context;

    public SnippetController(SnippetDbContext context)
    {
        _context = context;
    }

    // GET: api/snippet
    [HttpGet]
    public async Task<IActionResult> GetAllSnippets()
    {
        var snippets = await _context.Snippets.ToListAsync();
        return Ok(snippets);
    }

    // GET: api/snippet/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _context.Snippets.FindAsync(id);

        if (result == null)
        {
            return NotFound($"Snippet with ID {id} not found.");
        }

        return Ok(result);
    }

    // POST: api/snippet
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Snippet newSnippet)
    {
        _context.Snippets.Add(newSnippet);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = newSnippet.Id },
            newSnippet
        );
    }
}
