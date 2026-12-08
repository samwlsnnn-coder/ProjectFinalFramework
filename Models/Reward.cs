using System.ComponentModel.DataAnnotations;

namespace MembershipXXI.Models;

public class Reward
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [StringLength(250)]
    public string? Description { get; set; }

    public int PointsCost { get; set; }
    public int Stock { get; set; }
    public bool IsActive { get; set; } = true;
}
