namespace MembershipXXI.Models;

// Riwayat penukaran poin member dengan reward
public class Penukaran
{
    public int Id { get; set; }

    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;

    public int RewardId { get; set; }
    public Reward Reward { get; set; } = null!;

    public int PointsSpent { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
