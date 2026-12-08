using Microsoft.EntityFrameworkCore;
using MembershipXXI.Models;

namespace MembershipXXI.Data;

public static class CatalogSeeder
{
    // Data FIKTIF untuk Film, Bioskop, dan Reward. Tiap tabel dicek sendiri-sendiri,
    // jadi aman dijalankan walau tabel Members sudah berisi.
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        if (!await db.Films.AnyAsync())
        {
            db.Films.AddRange(
                new Film { Title = "Bintang di Atas Kota", Genre = "Drama", DurationMinutes = 112,
                    Rating = AgeRating.R13, Status = FilmStatus.NowShowing, TicketPrice = 50000 },
                new Film { Title = "Misi Terakhir", Genre = "Aksi", DurationMinutes = 128,
                    Rating = AgeRating.D17, Status = FilmStatus.NowShowing, TicketPrice = 55000 },
                new Film { Title = "Petualangan Si Kancil", Genre = "Animasi", DurationMinutes = 95,
                    Rating = AgeRating.SU, Status = FilmStatus.NowShowing, TicketPrice = 45000 },
                new Film { Title = "Rumah di Ujung Jalan", Genre = "Horor", DurationMinutes = 101,
                    Rating = AgeRating.D17, Status = FilmStatus.ComingSoon, TicketPrice = 50000 });
        }

        if (!await db.Bioskops.AnyAsync())
        {
            db.Bioskops.AddRange(
                new Bioskop { Name = "XXI Contoh Bandung", City = "Bandung",
                    Address = "Jl. Contoh No. 1, Bandung" },
                new Bioskop { Name = "XXI Contoh Jakarta", City = "Jakarta",
                    Address = "Jl. Contoh No. 2, Jakarta" });
        }

        if (!await db.Rewards.AnyAsync())
        {
            db.Rewards.AddRange(
                new Reward { Name = "Voucher popcorn", Description = "Satu popcorn ukuran regular",
                    PointsCost = 300, Stock = 50 },
                new Reward { Name = "Tiket gratis", Description = "Satu tiket reguler",
                    PointsCost = 1000, Stock = 20 },
                new Reward { Name = "Paket combo", Description = "Dua tiket + dua minuman",
                    PointsCost = 2500, Stock = 10 });
        }

        await db.SaveChangesAsync();
    }
}
