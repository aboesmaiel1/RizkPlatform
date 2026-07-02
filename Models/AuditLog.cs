using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RizkPlatform.Models;

public class AuditLog
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(500)]
    public string Action { get; set; } = string.Empty;

    [Column("Created_At")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    [Column("AdminID")]
    public int AdminId { get; set; }

    [ForeignKey(nameof(AdminId))]
    public virtual User Admin { get; set; } = null!;

    [Column("TargetUserID")]
    public int? TargetUserId { get; set; }

    [ForeignKey(nameof(TargetUserId))]
    public virtual User? TargetUser { get; set; }
}
