using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class SnippetController : ControllerBase
{
    private readonly SnippetDbContext _context;
    private readonly ILogger<SnippetController> _logger;

    // FIX: Inject ILogger via constructor
    public SnippetController(SnippetDbContext context, ILogger<SnippetController> logger)
    {
        _context = context;
        _logger = logger; 
    }

    [HttpGet]
    public async Task<IActionResult> GetAllSnippets([FromQuery] string? language = null , int page = 1, int pageSize = 10)
    {
        try
        {
            // FIX: Use lowercase '_logger'
            _logger.LogInformation("Fetching all snippets from the database.");
            var snippets = await _context.Snippets.ToListAsync();
            snippets = language != null ? snippets.FindAll(s => s.Language.Equals(language, StringComparison.OrdinalIgnoreCase)) : snippets;
            // FIX: Implement pagination
            var paginatedSnippets = snippets.Skip((page - 1) * pageSize).Take(pageSize);
            return Ok(paginatedSnippets);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while fetching all snippets.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        try
        {
            _logger.LogInformation("Fetching snippet with ID {Id} from the database.", id);
            var result = await _context.Snippets.FindAsync(id);
            if (result == null)
            {
                return NotFound($"Snippet with ID {id} not found.");
            }
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while fetching snippet with ID {Id}.", id);
            return StatusCode(500, "Internal server error");
        }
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

        try
        {
            _logger.LogInformation("Creating a new snippet with ID {Id}.", newSnippet.Id);
            _context.Snippets.Add(newSnippet);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = newSnippet.Id }, newSnippet);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while creating a new snippet.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSnippetRequest updateSnippetRequest)
    {
        try
        {
            _logger.LogInformation("Updating snippet with ID {Id}.", id);
            var existingSnippet = await _context.Snippets.FindAsync(id);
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
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while updating snippet with ID {Id}.", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            _logger.LogInformation("Deleting snippet with ID {Id}.", id);
            var existingSnippet = await _context.Snippets.FindAsync(id);
            if (existingSnippet == null)
            {
                return NotFound($"Snippet with ID {id} not found.");
            }
            _context.Snippets.Remove(existingSnippet);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while deleting snippet with ID {Id}.", id);
            return StatusCode(500, "Internal server error");
        }
    }
}   