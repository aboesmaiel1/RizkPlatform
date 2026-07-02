using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RizkPlatform.Models;

public class TransactionLog
{
    [Key]
    public int Id { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(50)]
    public string Type { get; set; } = string.Empty; // Freeze, Unfreeze, Transfer, Refund, Deduction, Commission, Recharge

    [Column("Created_At")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    [Column("WalletID")]
    public int WalletId { get; set; }

    [ForeignKey(nameof(WalletId))]
    public virtual Wallet Wallet { get; set; } = null!;
}
