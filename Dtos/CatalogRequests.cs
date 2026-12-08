using System.ComponentModel.DataAnnotations;
using MembershipXXI.Models;

namespace MembershipXXI.Dtos;

public class FilmWriteRequest
{
    [Required, StringLength(150)]
    [Display(Name = "Judul")]
    public string Title { get; set; } = "";

    [Required, StringLength(60)]
    [Display(Name = "Genre")]
    public string Genre { get; set; } = "";

    [Range(1, 600, ErrorMessage = "Durasi harus 1-600 menit.")]
    [Display(Name = "Durasi (menit)")]
    public int DurationMinutes { get; set; } = 90;

    [Display(Name = "Rating usia")]
    public AgeRating Rating { get; set; } = AgeRating.SU;

    [Display(Name = "Status")]
    public FilmStatus Status { get; set; } = FilmStatus.NowShowing;

    [Range(1000, 1000000, ErrorMessage = "Harga tiket harus Rp1.000 - Rp1.000.000.")]
    [Display(Name = "Harga tiket (Rp)")]
    public int TicketPrice { get; set; } = 50000;
}

public class BioskopWriteRequest
{
    [Required, StringLength(100)]
    [Display(Name = "Nama bioskop")]
    public string Name { get; set; } = "";

    [Required, StringLength(60)]
    [Display(Name = "Kota")]
    public string City { get; set; } = "";

    [Required, StringLength(250)]
    [Display(Name = "Alamat")]
    public string Address { get; set; } = "";

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;
}

public class RewardWriteRequest
{
    [Required, StringLength(100)]
    [Display(Name = "Nama reward")]
    public string Name { get; set; } = "";

    [StringLength(250)]
    [Display(Name = "Deskripsi")]
    public string? Description { get; set; }

    [Range(1, 1000000, ErrorMessage = "Biaya poin harus 1 - 1.000.000.")]
    [Display(Name = "Biaya poin")]
    public int PointsCost { get; set; } = 500;

    [Range(0, 100000, ErrorMessage = "Stok harus 0 - 100.000.")]
    [Display(Name = "Stok")]
    public int Stock { get; set; } = 10;

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;
}
