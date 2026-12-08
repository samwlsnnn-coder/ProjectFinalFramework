using System.ComponentModel.DataAnnotations;

namespace MembershipXXI.Dtos;

// Dipakai untuk POST, PUT, dan form MVC (Create/Edit)
public class MemberWriteRequest : IValidatableObject
{
    [Required, StringLength(16)]
    [Display(Name = "Nomor kartu")]
    public string CardNumber { get; set; } = "";

    [Required, StringLength(120)]
    [Display(Name = "Nama lengkap")]
    public string FullName { get; set; } = "";

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";

    [Required, StringLength(20)]
    [RegularExpression(@"^\+?[0-9]{8,15}$",
        ErrorMessage = "Nomor telepon harus 8-15 digit, boleh diawali +.")]
    [Display(Name = "Telepon")]
    public string Phone { get; set; } = "";

    [Display(Name = "Tanggal lahir")]
    public DateOnly BirthDate { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (BirthDate >= today || BirthDate < today.AddYears(-120))
            yield return new ValidationResult(
                "Tanggal lahir tidak valid.", new[] { nameof(BirthDate) });
    }
}

public class AddPointsRequest
{
    [Range(1, 100000)]
    public int Points { get; set; }
}
