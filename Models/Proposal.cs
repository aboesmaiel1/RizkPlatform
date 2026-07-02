using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RizkPlatform.Models;

public enum ProposalStatus
{
    Pending = 1,
    Accepted = 2,
    Rejected = 3
}

public class Proposal
{
    [Key]
    public int Id { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal VisitFee { get; set; }

    [Required]
    public ProposalStatus Status { get; set; } = ProposalStatus.Pending;

    [Required]
    public int ProviderId { get; set; }

    [ForeignKey(nameof(ProviderId))]
    public virtual User Provider { get; set; } = null!;

    [Required]
    public int ServiceRequestId { get; set; }

    [ForeignKey(nameof(ServiceRequestId))]
    public virtual ServiceRequest ServiceRequest { get; set; } = null!;

    // A proposal leads to a visit if accepted
    public virtual Visit? Visit { get; set; }
}
