using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MembershipXXI.Data;
using MembershipXXI.Dtos;
using MembershipXXI.Models;

namespace MembershipXXI.Controllers;

// Halaman web CRUD: /Member, /Member/Create, /Member/Edit/{id}, dst.
// Parameter "id" berisi CardNumber agar cocok dengan route default {controller}/{action}/{id?}.
public class MemberController : Controller
{
    private readonly ApplicationDbContext _db;
    public MemberController(ApplicationDbContext db) => _db = db;

    // READ (daftar + pencarian)
    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Members.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(m => m.FullName.Contains(q) || m.CardNumber.Contains(q));

        ViewData["q"] = q;
        return View(await query.OrderBy(m => m.CardNumber).ToListAsync());
    }

    // READ (detail)
    public async Task<IActionResult> Details(string id)
    {
        var member = await _db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.CardNumber == id);
        return member is null ? NotFound() : View(member);
    }

    // CREATE
    public IActionResult Create() => View(new MemberWriteRequest { BirthDate = new DateOnly(2000, 1, 1) });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MemberWriteRequest request)
    {
        if (await _db.Members.AnyAsync(m => m.CardNumber == request.CardNumber))
            ModelState.AddModelError(nameof(request.CardNumber), "Nomor kartu sudah terdaftar.");
        if (await _db.Members.AnyAsync(m => m.Email == request.Email))
            ModelState.AddModelError(nameof(request.Email), "Email sudah terdaftar.");
        if (!ModelState.IsValid) return View(request);

        _db.Members.Add(new Member
        {
            CardNumber = request.CardNumber,
            FullName = request.FullName,
            Email = request.Email,
            Phone = request.Phone,
            BirthDate = request.BirthDate
        });
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Member {request.FullName} berhasil ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    // UPDATE
    public async Task<IActionResult> Edit(string id)
    {
        var m = await _db.Members.AsNoTracking().FirstOrDefaultAsync(x => x.CardNumber == id);
        if (m is null) return NotFound();

        return View(new MemberWriteRequest
        {
            CardNumber = m.CardNumber,
            FullName = m.FullName,
            Email = m.Email,
            Phone = m.Phone,
            BirthDate = m.BirthDate
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, MemberWriteRequest request)
    {
        request.CardNumber = id; // nomor kartu tidak boleh diubah, abaikan nilai dari form
        ModelState.Remove(nameof(request.CardNumber));

        var member = await _db.Members.FirstOrDefaultAsync(m => m.CardNumber == id);
        if (member is null) return NotFound();

        if (await _db.Members.AnyAsync(m => m.Email == request.Email && m.Id != member.Id))
            ModelState.AddModelError(nameof(request.Email), "Email sudah dipakai member lain.");
        if (!ModelState.IsValid) return View(request);

        member.FullName = request.FullName;
        member.Email = request.Email;
        member.Phone = request.Phone;
        member.BirthDate = request.BirthDate;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Perubahan member disimpan.";
        return RedirectToAction(nameof(Index));
    }

    // DELETE (halaman konfirmasi, lalu POST)
    public async Task<IActionResult> Delete(string id)
    {
        var member = await _db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.CardNumber == id);
        return member is null ? NotFound() : View(member);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var member = await _db.Members.FirstOrDefaultAsync(m => m.CardNumber == id);
        if (member is not null)
        {
            _db.Members.Remove(member);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Member dihapus.";
        }
        return RedirectToAction(nameof(Index));
    }
}
