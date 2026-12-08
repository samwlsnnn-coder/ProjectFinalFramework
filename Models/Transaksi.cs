namespace MembershipXXI.Models;

// Pembelian tiket oleh member. Data harga disalin (snapshot) agar riwayat
// tidak berubah walau harga film diubah di kemudian hari.
public class Transaksi
{
    // Aturan poin: setiap Rp1.000 belanja = 1 poin. Ubah angka ini jika aturannya berbeda.
    public const int RupiahPerPoint = 1000;

    public int Id { get; set; }

    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;

    public int FilmId { get; set; }
    public Film Film { get; set; } = null!;

    public int BioskopId { get; set; }
    public Bioskop Bioskop { get; set; } = null!;

    public int TicketCount { get; set; }
    public int PricePerTicket { get; set; }
    public int TotalAmount { get; set; }
    public int PointsEarned { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
