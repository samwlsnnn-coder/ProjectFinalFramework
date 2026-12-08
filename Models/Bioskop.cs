using System.ComponentModel.DataAnnotations;

namespace MembershipXXI.Models;

public class Bioskop
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, StringLength(60)]
    public string City { get; set; } = "";

    [Required, StringLength(250)]
    public string Address { get; set; } = "";

    public bool IsActive { get; set; } = true;
}
