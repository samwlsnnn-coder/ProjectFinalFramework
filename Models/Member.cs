using System.ComponentModel.DataAnnotations;

namespace MembershipXXI.Models;

public enum MembershipTier { Regular, Silver, Gold, Platinum }

public class Member
{
    public int Id { get; set; }

    [Required, StringLength(16)]
    public string CardNumber { get; set; } = "";   // kunci bisnis, UNIQUE

    [Required, StringLength(120)]
    public string FullName { get; set; } = "";

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";

    [Required, StringLength(20)]
    public string Phone { get; set; } = "";

    public DateOnly BirthDate { get; set; }

    public MembershipTier Tier { get; set; } = MembershipTier.Regular;
    public int Points { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    // Tambah poin lalu hitung ulang tier (diatur server, bukan klien).
    // Tier hanya bisa naik: poin yang sudah dipakai untuk menukar reward
    // tidak menurunkan tier member.
    public void AddPoints(int amount)
    {
        Points += amount;
        var newTier = TierFor(Points);
        if (newTier > Tier) Tier = newTier;
    }

    // Kurangi poin untuk penukaran reward. Mengembalikan false jika poin tidak cukup.
    public bool TryRedeemPoints(int amount)
    {
        if (amount <= 0 || Points < amount) return false;
        Points -= amount;
        return true;
    }

    public static MembershipTier TierFor(int points) => points switch
    {
        >= 10000 => MembershipTier.Platinum,
        >= 5000  => MembershipTier.Gold,
        >= 1000  => MembershipTier.Silver,
        _        => MembershipTier.Regular
    };
}
