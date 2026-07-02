using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RizkPlatform.Models;

public enum RechargeRequestStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3
}

public class RechargeRequest
{
    [Key]
    public int Id { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(100)]
    public string ReferenceNumber { get; set; } = string.Empty;

    [Required]
    public RechargeRequestStatus Status { get; set; } = RechargeRequestStatus.Pending;

    [Column("Created_At")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public int WalletId { get; set; }

    [ForeignKey(nameof(WalletId))]
    public virtual Wallet Wallet { get; set; } = null!;
}
