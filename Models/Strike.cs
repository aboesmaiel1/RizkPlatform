using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RizkPlatform.Models;

public class Strike
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(500)]
    public string Reason { get; set; } = string.Empty;

    [Column("Created_At")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    [Column("ProviderID")]
    public int ProviderId { get; set; }

    [ForeignKey(nameof(ProviderId))]
    public virtual User Provider { get; set; } = null!;
}
