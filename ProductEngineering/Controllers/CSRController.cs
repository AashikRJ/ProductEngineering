using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using YourProjectNamespace.Models;
using YourProjectNamespace.Data;

[ApiController]
[Route("api/[controller]")]
public class CSRController : ControllerBase
{
    private readonly AppDbContext _context;

    public CSRController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/csr
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CSR>>> GetAllCSRs()
    {
        return await _context.CSRs.ToListAsync();
    }

    // GET: api/csr/5
    [HttpGet("{id}")]
    public async Task<ActionResult<CSR>> GetCSR(int id)
    {
        var csr = await _context.CSRs.FindAsync(id);
        if (csr == null)
            return NotFound();

        return csr;
    }

    // POST: api/csr
    [HttpPost]
    public async Task<ActionResult<CSR>> CreateCSR([FromBody] CSR csr)
    {
        _context.CSRs.Add(csr);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCSR), new { id = csr.Id }, csr);
    }

    // PUT: api/csr/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCSR(int id, [FromBody] CSR updatedCSR)
    {
        if (id != updatedCSR.Id)
            return BadRequest();

        _context.Entry(updatedCSR).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.CSRs.AnyAsync(c => c.Id == id))
                return NotFound();
            throw;
        }

        return NoContent();
    }

    // DELETE: api/csr/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCSR(int id)
    {
        var csr = await _context.CSRs.FindAsync(id);
        if (csr == null)
            return NotFound();

        _context.CSRs.Remove(csr);
        await _context.SaveChangesAsync();

        return Ok("CSR deleted");
    }
}
