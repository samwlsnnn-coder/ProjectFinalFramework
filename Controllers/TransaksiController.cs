using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MembershipXXI.Data;
using MembershipXXI.Dtos;
using MembershipXXI.Models;

namespace MembershipXXI.Controllers;

// Pembelian tiket: /Transaksi, /Transaksi/Create, /Transaksi/Details/{id}.
// Transaksi tidak bisa diubah atau dihapus agar riwayat poin tetap konsisten.
public class TransaksiController : Controller
{
    private readonly ApplicationDbContext _db;
    public TransaksiController(ApplicationDbContext db) => _db = db;

    // READ (riwayat, bisa difilter per nomor kartu member)
    public async Task<IActionResult> Index(string? card)
    {
        var query = _db.Transaksis.AsNoTracking()
            .Include(t => t.Member).Include(t => t.Film).Include(t => t.Bioskop)
            .AsQueryable();
        if (!string.IsNullOrWhiteSpace(card))
            query = query.Where(t => t.Member.CardNumber == card);

        ViewData["card"] = card;
        return View(await query.OrderByDescending(t => t.CreatedAt).Take(200).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var trx = await _db.Transaksis.AsNoTracking()
            .Include(t => t.Member).Include(t => t.Film).Include(t => t.Bioskop)
            .FirstOrDefaultAsync(t => t.Id == id);
        return trx is null ? NotFound() : View(trx);
    }

    // CREATE (card boleh diisi dari tautan di halaman detail member)
    public async Task<IActionResult> Create(string? card)
    {
        await LoadLookups();
        return View(new TransaksiCreateRequest { CardNumber = card ?? "" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TransaksiCreateRequest request)
    {
        var member = await _db.Members.FirstOrDefaultAsync(m => m.CardNumber == request.CardNumber);
        if (member is null)
            ModelState.AddModelError(nameof(request.CardNumber), "Member tidak ditemukan.");
        else if (!member.IsActive)
            ModelState.AddModelError(nameof(request.CardNumber), "Member ini nonaktif.");

        var film = await _db.Films.FirstOrDefaultAsync(f => f.Id == request.FilmId);
        if (film is null)
            ModelState.AddModelError(nameof(request.FilmId), "Film tidak ditemukan.");
        else if (film.Status != FilmStatus.NowShowing)
            ModelState.AddModelError(nameof(request.FilmId), "Film ini sedang tidak tayang.");

        var bioskop = await _db.Bioskops.FirstOrDefaultAsync(b => b.Id == request.BioskopId);
        if (bioskop is null)
            ModelState.AddModelError(nameof(request.BioskopId), "Bioskop tidak ditemukan.");
        else if (!bioskop.IsActive)
            ModelState.AddModelError(nameof(request.BioskopId), "Bioskop ini nonaktif.");

        if (!ModelState.IsValid)
        {
            await LoadLookups();
            return View(request);
        }

        // Harga dan poin dihitung di server, bukan dari form
        var total = film!.TicketPrice * request.TicketCount;
        var points = total / Transaksi.RupiahPerPoint;
        var tierBefore = member!.Tier;

        var trx = new Transaksi
        {
            MemberId = member.Id,
            FilmId = film.Id,
            BioskopId = bioskop!.Id,
            TicketCount = request.TicketCount,
            PricePerTicket = film.TicketPrice,
            TotalAmount = total,
            PointsEarned = points
        };
        member.AddPoints(points);
        _db.Transaksis.Add(trx);
        await _db.SaveChangesAsync(); // satu transaksi database: transaksi + poin member

        var msg = $"Transaksi berhasil. {member.FullName} mendapat {points:N0} poin.";
        if (member.Tier != tierBefore) msg += $" Tier naik menjadi {member.Tier}.";
        TempData["Success"] = msg;
        return RedirectToAction(nameof(Details), new { id = trx.Id });
    }

    private async Task LoadLookups()
    {
        var members = await _db.Members.AsNoTracking().Where(m => m.IsActive)
            .OrderBy(m => m.FullName)
            .Select(m => new { m.CardNumber, m.FullName }).ToListAsync();
        ViewData["Members"] = members
            .Select(m => new SelectListItem(m.FullName + " (" + m.CardNumber + ")", m.CardNumber))
            .ToList();

        var films = await _db.Films.AsNoTracking().Where(f => f.Status == FilmStatus.NowShowing)
            .OrderBy(f => f.Title)
            .Select(f => new { f.Id, f.Title, f.TicketPrice }).ToListAsync();
        ViewData["Films"] = films
            .Select(f => new SelectListItem(f.Title + " - Rp " + f.TicketPrice.ToString("N0"), f.Id.ToString()))
            .ToList();

        var bioskops = await _db.Bioskops.AsNoTracking().Where(b => b.IsActive)
            .OrderBy(b => b.City).ThenBy(b => b.Name)
            .Select(b => new { b.Id, b.Name, b.City }).ToListAsync();
        ViewData["Bioskops"] = bioskops
            .Select(b => new SelectListItem(b.Name + " (" + b.City + ")", b.Id.ToString()))
            .ToList();
    }
}
