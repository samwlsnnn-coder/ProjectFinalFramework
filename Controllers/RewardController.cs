using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MembershipXXI.Data;
using MembershipXXI.Dtos;
using MembershipXXI.Models;

namespace MembershipXXI.Controllers;

// Halaman web CRUD katalog reward: /Reward, /Reward/Create, /Reward/Edit/{id}, dst.
// Penukaran poin ada di PenukaranController.
public class RewardController : Controller
{
    private readonly ApplicationDbContext _db;
    public RewardController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Rewards.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(r => r.Name.Contains(q));

        ViewData["q"] = q;
        return View(await query.OrderBy(r => r.PointsCost).ToListAsync());
    }

    public IActionResult Create() => View(new RewardWriteRequest());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RewardWriteRequest request)
    {
        if (!ModelState.IsValid) return View(request);

        _db.Rewards.Add(new Reward
        {
            Name = request.Name,
            Description = request.Description,
            PointsCost = request.PointsCost,
            Stock = request.Stock,
            IsActive = request.IsActive
        });
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Reward {request.Name} berhasil ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var r = await _db.Rewards.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (r is null) return NotFound();

        ViewData["RewardId"] = r.Id;
        return View(new RewardWriteRequest
        {
            Name = r.Name,
            Description = r.Description,
            PointsCost = r.PointsCost,
            Stock = r.Stock,
            IsActive = r.IsActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RewardWriteRequest request)
    {
        var reward = await _db.Rewards.FirstOrDefaultAsync(x => x.Id == id);
        if (reward is null) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewData["RewardId"] = id;
            return View(request);
        }

        reward.Name = request.Name;
        reward.Description = request.Description;
        reward.PointsCost = request.PointsCost;
        reward.Stock = request.Stock;
        reward.IsActive = request.IsActive;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Perubahan reward disimpan.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var reward = await _db.Rewards.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return reward is null ? NotFound() : View(reward);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var reward = await _db.Rewards.FirstOrDefaultAsync(x => x.Id == id);
        if (reward is null) return RedirectToAction(nameof(Index));

        if (await _db.Penukarans.AnyAsync(p => p.RewardId == id))
        {
            TempData["Error"] = $"Reward {reward.Name} sudah pernah ditukar sehingga tidak bisa dihapus. " +
                                "Nonaktifkan saja lewat menu Ubah.";
            return RedirectToAction(nameof(Index));
        }

        _db.Rewards.Remove(reward);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Reward dihapus.";
        return RedirectToAction(nameof(Index));
    }
}
