using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Collections.Generic;
using YourProjectNamespace.Models;
using YourProjectNamespace.Data;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/admin
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Admin>>> GetAllAdmins()
    {
        return await _context.Admins.ToListAsync();
    }

    // GET: api/admin/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Admin>> GetAdmin(int id)
    {
        var admin = await _context.Admins.FindAsync(id);
        if (admin == null)
            return NotFound();

        return admin;
    }

    // POST: api/admin
    [HttpPost]
    public async Task<ActionResult<Admin>> CreateAdmin([FromBody] Admin admin)
    {
        _context.Admins.Add(admin);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAdmin), new { id = admin.Id }, admin);
    }

    // PUT: api/admin/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAdmin(int id, [FromBody] Admin updatedAdmin)
    {
        if (id != updatedAdmin.Id)
            return BadRequest();

        _context.Entry(updatedAdmin).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Admins.Any(a => a.Id == id))
                return NotFound();
            throw;
        }

        return NoContent();
    }

    // DELETE: api/admin/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAdmin(int id)
    {
        var admin = await _context.Admins.FindAsync(id);
        if (admin == null)
            return NotFound();

        _context.Admins.Remove(admin);
        await _context.SaveChangesAsync();

        return Ok("Admin deleted");
    }
}
