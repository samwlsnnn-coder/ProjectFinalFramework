using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace MembershipXXI.Models;

public static class EnumLabels
{
    // Ambil teks [Display(Name = "...")] dari nilai enum, untuk ditampilkan di view
    public static string Label(this Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        return member?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? value.ToString();
    }
}
