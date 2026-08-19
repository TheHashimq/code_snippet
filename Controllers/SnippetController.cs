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
        try{
       var snippets = await _context.Snippets.ToListAsync();
        } catch(Exception ex){
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
        return Ok(snippets);
    }

    // GET: api/snippet/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        try{
            var result = await _context.Snippets.FindAsync(id);
        } catch(Exception ex){
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }

        if (result == null)
        {
            return NotFound($"Snippet with ID {id} not found.");
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSnippetRequest newSnippetRequest)
    {
        var newSnippet = new Snippet
        {
            Id = Guid.NewGuid(),
            Title = newSnippetRequest.Title,
            Language = newSnippetRequest.Language,
            Code = newSnippetRequest.Code,
            CreatedAt = DateTime.UtcNow
        };

try{        
        _context.Snippets.Add(newSnippet);
        await _context.SaveChangesAsync();
} catch(Exception ex){  
        return StatusCode(500, $"Internal server error: {ex.Message}");
    }
  return CreatedAtAction(
            nameof(GetById),
            new { id = newSnippet.Id },
            newSnippet
        );
    } 

    // PUT api/snippet/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSnippetRequest updateSnippetRequest)
    {
        try {
        var existingSnippet = await _context.Snippets.FindAsync(id);
        } catch(Exception ex){
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
        if (existingSnippet == null)
        {
            return NotFound($"Snippet with ID {id} not found.");
        }

        existingSnippet.Title = updateSnippetRequest.Title ?? existingSnippet.Title;
        existingSnippet.Code = updateSnippetRequest.Code ?? existingSnippet.Code;
        existingSnippet.Language = updateSnippetRequest.Language ?? existingSnippet.Language;

        await _context.SaveChangesAsync();

        return Ok(existingSnippet);
   }

   // DELETE api/snippet/{id}
   [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try{
            var existingSnippet = await _context.Snippets.FindAsync(id);
        } catch(Exception ex){
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }

        if (existingSnippet == null)
        {
            return NotFound($"Snippet with ID {id} not found.");
        }


try{
       _context.Snippets.Remove(existingSnippet);
        await _context.SaveChangesAsync();
} catch(Exception ex){
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
        return NoContent();
    }
}