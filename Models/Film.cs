using System.ComponentModel.DataAnnotations;

namespace MembershipXXI.Models;

public enum FilmStatus
{
    [Display(Name = "Sedang tayang")] NowShowing,
    [Display(Name = "Segera tayang")] ComingSoon,
    [Display(Name = "Turun layar")] Ended
}

public enum AgeRating
{
    [Display(Name = "SU")]  SU,
    [Display(Name = "13+")] R13,
    [Display(Name = "17+")] D17,
    [Display(Name = "21+")] D21
}

public class Film
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = "";

    [Required, StringLength(60)]
    public string Genre { get; set; } = "";

    public int DurationMinutes { get; set; }
    public AgeRating Rating { get; set; } = AgeRating.SU;
    public FilmStatus Status { get; set; } = FilmStatus.NowShowing;

    // Harga per tiket dalam rupiah (bilangan bulat, tanpa desimal)
    public int TicketPrice { get; set; }
}
