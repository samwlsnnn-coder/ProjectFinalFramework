using System.ComponentModel.DataAnnotations;

namespace MembershipXXI.Dtos;

public class TransaksiCreateRequest
{
    [Required(ErrorMessage = "Pilih member.")]
    [Display(Name = "Member")]
    public string CardNumber { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Pilih film.")]
    [Display(Name = "Film")]
    public int FilmId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Pilih bioskop.")]
    [Display(Name = "Bioskop")]
    public int BioskopId { get; set; }

    [Range(1, 10, ErrorMessage = "Jumlah tiket harus 1-10.")]
    [Display(Name = "Jumlah tiket")]
    public int TicketCount { get; set; } = 1;
}

public class PenukaranCreateRequest
{
    [Required(ErrorMessage = "Pilih member.")]
    [Display(Name = "Member")]
    public string CardNumber { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Pilih reward.")]
    [Display(Name = "Reward")]
    public int RewardId { get; set; }
}
