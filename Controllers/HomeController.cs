using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MembershipXXI.Data;
using MembershipXXI.Models;

namespace MembershipXXI.Controllers;

// Beranda: ringkasan angka penting + pintasan ke semua fitur.
public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;
    public HomeController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var vm = new HomeViewModel
        {
            MemberCount = await _db.Members.CountAsync(),
            NowShowingCount = await _db.Films.CountAsync(f => f.Status == FilmStatus.NowShowing),
            CinemaCount = await _db.Bioskops.CountAsync(b => b.IsActive),
            TransaksiCount = await _db.Transaksis.CountAsync(),
            PenukaranCount = await _db.Penukarans.CountAsync(),
            TotalRevenue = await _db.Transaksis.SumAsync(t => (long)t.TotalAmount),
            TotalPointsEarned = await _db.Transaksis.SumAsync(t => (long)t.PointsEarned),

            NowShowing = await _db.Films.AsNoTracking()
                .Where(f => f.Status == FilmStatus.NowShowing)
                .OrderBy(f => f.Title).Take(4).ToListAsync(),

            TopMembers = await _db.Members.AsNoTracking()
                .OrderByDescending(m => m.Points).Take(5).ToListAsync(),

            RecentTransaksi = await _db.Transaksis.AsNoTracking()
                .Include(t => t.Member).Include(t => t.Film).Include(t => t.Bioskop)
                .OrderByDescending(t => t.CreatedAt).Take(5).ToListAsync()
        };

        var tiers = await _db.Members.GroupBy(m => m.Tier)
            .Select(g => new { Tier = g.Key, Count = g.Count() }).ToListAsync();
        foreach (var t in tiers) vm.TierCounts[t.Tier] = t.Count;

        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
