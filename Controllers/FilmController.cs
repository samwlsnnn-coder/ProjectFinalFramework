using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MembershipXXI.Data;
using MembershipXXI.Dtos;
using MembershipXXI.Models;

namespace MembershipXXI.Controllers;

// Halaman web CRUD film: /Film, /Film/Create, /Film/Edit/{id}, dst.
public class FilmController : Controller
{
    private readonly ApplicationDbContext _db;
    public FilmController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Films.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(f => f.Title.Contains(q) || f.Genre.Contains(q));

        ViewData["q"] = q;
        return View(await query.OrderBy(f => f.Title).ToListAsync());
    }

    public IActionResult Create() => View(new FilmWriteRequest());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FilmWriteRequest request)
    {
        if (!ModelState.IsValid) return View(request);

        _db.Films.Add(new Film
        {
            Title = request.Title,
            Genre = request.Genre,
            DurationMinutes = request.DurationMinutes,
            Rating = request.Rating,
            Status = request.Status,
            TicketPrice = request.TicketPrice
        });
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Film {request.Title} berhasil ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var f = await _db.Films.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (f is null) return NotFound();

        ViewData["FilmId"] = f.Id;
        return View(new FilmWriteRequest
        {
            Title = f.Title,
            Genre = f.Genre,
            DurationMinutes = f.DurationMinutes,
            Rating = f.Rating,
            Status = f.Status,
            TicketPrice = f.TicketPrice
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, FilmWriteRequest request)
    {
        var film = await _db.Films.FirstOrDefaultAsync(x => x.Id == id);
        if (film is null) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewData["FilmId"] = id;
            return View(request);
        }

        film.Title = request.Title;
        film.Genre = request.Genre;
        film.DurationMinutes = request.DurationMinutes;
        film.Rating = request.Rating;
        film.Status = request.Status;
        film.TicketPrice = request.TicketPrice;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Perubahan film disimpan.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var film = await _db.Films.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return film is null ? NotFound() : View(film);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var film = await _db.Films.FirstOrDefaultAsync(x => x.Id == id);
        if (film is null) return RedirectToAction(nameof(Index));

        if (await _db.Transaksis.AnyAsync(t => t.FilmId == id))
        {
            TempData["Error"] = $"Film {film.Title} sudah punya riwayat transaksi sehingga tidak bisa dihapus. " +
                                "Ubah statusnya menjadi \"Turun layar\" saja.";
            return RedirectToAction(nameof(Index));
        }

        _db.Films.Remove(film);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Film dihapus.";
        return RedirectToAction(nameof(Index));
    }
}
