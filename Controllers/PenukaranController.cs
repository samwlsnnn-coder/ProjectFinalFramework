using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MembershipXXI.Data;
using MembershipXXI.Dtos;
using MembershipXXI.Models;

namespace MembershipXXI.Controllers;

// Penukaran poin dengan reward: /Penukaran, /Penukaran/Create.
public class PenukaranController : Controller
{
    private readonly ApplicationDbContext _db;
    public PenukaranController(ApplicationDbContext db) => _db = db;

    // READ (riwayat, bisa difilter per nomor kartu member)
    public async Task<IActionResult> Index(string? card)
    {
        var query = _db.Penukarans.AsNoTracking()
            .Include(p => p.Member).Include(p => p.Reward)
            .AsQueryable();
        if (!string.IsNullOrWhiteSpace(card))
            query = query.Where(p => p.Member.CardNumber == card);

        ViewData["card"] = card;
        return View(await query.OrderByDescending(p => p.CreatedAt).Take(200).ToListAsync());
    }

    public async Task<IActionResult> Create(string? card)
    {
        await LoadLookups();
        return View(new PenukaranCreateRequest { CardNumber = card ?? "" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PenukaranCreateRequest request)
    {
        var member = await _db.Members.FirstOrDefaultAsync(m => m.CardNumber == request.CardNumber);
        if (member is null)
            ModelState.AddModelError(nameof(request.CardNumber), "Member tidak ditemukan.");
        else if (!member.IsActive)
            ModelState.AddModelError(nameof(request.CardNumber), "Member ini nonaktif.");

        var reward = await _db.Rewards.FirstOrDefaultAsync(r => r.Id == request.RewardId);
        if (reward is null)
            ModelState.AddModelError(nameof(request.RewardId), "Reward tidak ditemukan.");
        else if (!reward.IsActive)
            ModelState.AddModelError(nameof(request.RewardId), "Reward ini nonaktif.");
        else if (reward.Stock <= 0)
            ModelState.AddModelError(nameof(request.RewardId), "Stok reward habis.");

        if (member is not null && reward is not null && member.Points < reward.PointsCost)
            ModelState.AddModelError(nameof(request.RewardId),
                $"Poin tidak cukup. Dibutuhkan {reward.PointsCost:N0}, poin member {member.Points:N0}.");

        if (!ModelState.IsValid)
        {
            await LoadLookups();
            return View(request);
        }

        member!.TryRedeemPoints(reward!.PointsCost);
        reward.Stock -= 1;
        _db.Penukarans.Add(new Penukaran
        {
            MemberId = member.Id,
            RewardId = reward.Id,
            PointsSpent = reward.PointsCost
        });
        await _db.SaveChangesAsync(); // poin, stok, dan riwayat disimpan bersamaan

        TempData["Success"] = $"{member.FullName} berhasil menukar {reward.PointsCost:N0} poin dengan {reward.Name}. " +
                              $"Sisa poin: {member.Points:N0}.";
        return RedirectToAction(nameof(Index), new { card = member.CardNumber });
    }

    private async Task LoadLookups()
    {
        var members = await _db.Members.AsNoTracking().Where(m => m.IsActive)
            .OrderBy(m => m.FullName)
            .Select(m => new { m.CardNumber, m.FullName, m.Points }).ToListAsync();
        ViewData["Members"] = members
            .Select(m => new SelectListItem(
                m.FullName + " (" + m.CardNumber + ") - " + m.Points.ToString("N0") + " poin", m.CardNumber))
            .ToList();

        var rewards = await _db.Rewards.AsNoTracking().Where(r => r.IsActive && r.Stock > 0)
            .OrderBy(r => r.PointsCost)
            .Select(r => new { r.Id, r.Name, r.PointsCost, r.Stock }).ToListAsync();
        ViewData["Rewards"] = rewards
            .Select(r => new SelectListItem(
                r.Name + " - " + r.PointsCost.ToString("N0") + " poin (stok " + r.Stock + ")", r.Id.ToString()))
            .ToList();
    }
}
