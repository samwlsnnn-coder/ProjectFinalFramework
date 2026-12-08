namespace MembershipXXI.Models;

// Data ringkasan untuk halaman beranda (dashboard)
public class HomeViewModel
{
    public int MemberCount { get; set; }
    public int NowShowingCount { get; set; }
    public int CinemaCount { get; set; }
    public int TransaksiCount { get; set; }
    public int PenukaranCount { get; set; }
    public long TotalRevenue { get; set; }
    public long TotalPointsEarned { get; set; }

    public Dictionary<MembershipTier, int> TierCounts { get; set; } = new();
    public List<Film> NowShowing { get; set; } = new();
    public List<Member> TopMembers { get; set; } = new();
    public List<Transaksi> RecentTransaksi { get; set; } = new();
}
