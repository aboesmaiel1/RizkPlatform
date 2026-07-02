using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RizkPlatform.Models;

public class ProviderProfile
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public virtual User User { get; set; } = null!;

    [Required]
    [StringLength(1000)]
    public string Bio { get; set; } = string.Empty;

    [Required]
    [StringLength(255)]
    public string CriminalRecord { get; set; } = string.Empty;

    [Required]
    [StringLength(255)]
    public string NationalIdCardImage { get; set; } = string.Empty;

    [Range(0, 100)]
    public int YearsOfExperience { get; set; }

    [Required]
    public int CategoryId { get; set; }

    [ForeignKey(nameof(CategoryId))]
    public virtual Category Category { get; set; } = null!;
}
