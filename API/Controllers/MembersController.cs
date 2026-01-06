using API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly AppDbContext _context;

    public MembersController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/members
    [HttpGet]
    public async Task<IActionResult> GetMembers()
    {
        var users = await _context.Users.ToListAsync();
        return Ok(users);
    }

    // GET: api/members/bob-id
    [HttpGet("{id}")]
    public async Task<IActionResult> GetMember(string id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            return NotFound();

        return Ok(user);
    }
}   
    