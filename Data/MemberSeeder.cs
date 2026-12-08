using Microsoft.EntityFrameworkCore;
using MembershipXXI.Models;

namespace MembershipXXI.Data;

public static class MemberSeeder
{
    // Data FIKTIF. Jangan memakai data pribadi asli.
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        if (await db.Members.AnyAsync()) return;

        db.Members.AddRange(
            new Member { CardNumber = "XXI0000000001", FullName = "Budi Santoso",
                Email = "budi.demo@example.com", Phone = "081200000001",
                BirthDate = new DateOnly(2001, 3, 14), Points = 250,
                Tier = MembershipTier.Regular },
            new Member { CardNumber = "XXI0000000002", FullName = "Siti Rahma",
                Email = "siti.demo@example.com", Phone = "081200000002",
                BirthDate = new DateOnly(1999, 8, 2), Points = 2400,
                Tier = MembershipTier.Silver },
            new Member { CardNumber = "XXI0000000003", FullName = "Andi Wijaya",
                Email = "andi.demo@example.com", Phone = "081200000003",
                BirthDate = new DateOnly(1995, 11, 27), Points = 6100,
                Tier = MembershipTier.Gold }
        );
        await db.SaveChangesAsync();
    }
}
