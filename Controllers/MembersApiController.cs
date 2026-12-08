using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using MembershipXXI.Data;
using MembershipXXI.Dtos;
using MembershipXXI.Models;

namespace MembershipXXI.Controllers;

[ApiController]
[Route("api/members")]
public class MembersApiController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public MembersApiController(ApplicationDbContext db) => _db = db;

    // GET /api/members
    [HttpGet]
    public async Task<ActionResult<List<Member>>> GetAll()
        => Ok(await _db.Members.AsNoTracking().OrderBy(m => m.CardNumber).ToListAsync());

    // GET /api/members/{cardNumber}
    [HttpGet("{cardNumber}")]
    public async Task<ActionResult<Member>> GetByCardNumber(string cardNumber)
    {
        var member = await _db.Members.AsNoTracking()
            .FirstOrDefaultAsync(m => m.CardNumber == cardNumber);
        return member is null
            ? NotFound(new { message = "Member not found." })
            : Ok(member);
    }

    // POST /api/members
    [HttpPost]
    public async Task<ActionResult<Member>> Create(MemberWriteRequest request)
    {
        if (await _db.Members.AnyAsync(m => m.CardNumber == request.CardNumber))
            return Conflict(new { message = "Card number already exists." });
        if (await _db.Members.AnyAsync(m => m.Email == request.Email))
            return Conflict(new { message = "Email already exists." });

        var member = new Member
        {
            CardNumber = request.CardNumber,
            FullName = request.FullName,
            Email = request.Email,
            Phone = request.Phone,
            BirthDate = request.BirthDate
            // Tier, Points, JoinedAt, IsActive memakai nilai default server
        };

        _db.Members.Add(member);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsDuplicateKey(ex))
        {
            return Conflict(new { message = "Card number or email already exists." });
        }

        return CreatedAtAction(nameof(GetByCardNumber),
            new { cardNumber = member.CardNumber }, member);
    }

    // PUT /api/members/{cardNumber}
    [HttpPut("{cardNumber}")]
    public async Task<IActionResult> Update(string cardNumber, MemberWriteRequest request)
    {
        if (cardNumber != request.CardNumber)
            return BadRequest(new { message = "Route card number must match body card number." });

        var member = await _db.Members.FirstOrDefaultAsync(m => m.CardNumber == cardNumber);
        if (member is null)
            return NotFound(new { message = "Member not found." });

        if (await _db.Members.AnyAsync(m => m.Email == request.Email && m.Id != member.Id))
            return Conflict(new { message = "Email already exists." });

        member.FullName = request.FullName;
        member.Email = request.Email;
        member.Phone = request.Phone;
        member.BirthDate = request.BirthDate;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsDuplicateKey(ex))
        {
            return Conflict(new { message = "Email already exists." });
        }
        return NoContent();
    }

    // POST /api/members/{cardNumber}/points  -> tambah poin, tier naik otomatis
    [HttpPost("{cardNumber}/points")]
    public async Task<ActionResult<Member>> AddPoints(string cardNumber, AddPointsRequest request)
    {
        var member = await _db.Members.FirstOrDefaultAsync(m => m.CardNumber == cardNumber);
        if (member is null)
            return NotFound(new { message = "Member not found." });

        member.AddPoints(request.Points);
        await _db.SaveChangesAsync();
        return Ok(member);
    }

    // DELETE /api/members/{cardNumber}
    [HttpDelete("{cardNumber}")]
    public async Task<IActionResult> Delete(string cardNumber)
    {
        var member = await _db.Members.FirstOrDefaultAsync(m => m.CardNumber == cardNumber);
        if (member is null)
            return NotFound(new { message = "Member not found." });

        _db.Members.Remove(member);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static bool IsDuplicateKey(DbUpdateException ex) =>
        ex.InnerException is MySqlException mysql && mysql.Number == 1062;
}
