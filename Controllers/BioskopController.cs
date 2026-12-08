using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MembershipXXI.Data;
using MembershipXXI.Dtos;
using MembershipXXI.Models;

namespace MembershipXXI.Controllers;

// Halaman web CRUD bioskop: /Bioskop, /Bioskop/Create, /Bioskop/Edit/{id}, dst.
public class BioskopController : Controller
{
    private readonly ApplicationDbContext _db;
    public BioskopController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Bioskops.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(b => b.Name.Contains(q) || b.City.Contains(q));

        ViewData["q"] = q;
        return View(await query.OrderBy(b => b.City).ThenBy(b => b.Name).ToListAsync());
    }

    public IActionResult Create() => View(new BioskopWriteRequest());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BioskopWriteRequest request)
    {
        if (!ModelState.IsValid) return View(request);

        _db.Bioskops.Add(new Bioskop
        {
            Name = request.Name,
            City = request.City,
            Address = request.Address,
            IsActive = request.IsActive
        });
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Bioskop {request.Name} berhasil ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var b = await _db.Bioskops.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (b is null) return NotFound();

        ViewData["BioskopId"] = b.Id;
        return View(new BioskopWriteRequest
        {
            Name = b.Name,
            City = b.City,
            Address = b.Address,
            IsActive = b.IsActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BioskopWriteRequest request)
    {
        var bioskop = await _db.Bioskops.FirstOrDefaultAsync(x => x.Id == id);
        if (bioskop is null) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewData["BioskopId"] = id;
            return View(request);
        }

        bioskop.Name = request.Name;
        bioskop.City = request.City;
        bioskop.Address = request.Address;
        bioskop.IsActive = request.IsActive;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Perubahan bioskop disimpan.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var bioskop = await _db.Bioskops.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return bioskop is null ? NotFound() : View(bioskop);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var bioskop = await _db.Bioskops.FirstOrDefaultAsync(x => x.Id == id);
        if (bioskop is null) return RedirectToAction(nameof(Index));

        if (await _db.Transaksis.AnyAsync(t => t.BioskopId == id))
        {
            TempData["Error"] = $"Bioskop {bioskop.Name} sudah punya riwayat transaksi sehingga tidak bisa dihapus. " +
                                "Nonaktifkan saja lewat menu Ubah.";
            return RedirectToAction(nameof(Index));
        }

        _db.Bioskops.Remove(bioskop);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Bioskop dihapus.";
        return RedirectToAction(nameof(Index));
    }
}
