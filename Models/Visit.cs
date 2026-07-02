using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RizkPlatform.Models;

public enum VisitStatus
{
    Pending = 1,
    On_The_Way = 2,
    Arrived = 3,
    Rejected_Under_Investigation = 4,
    Completed = 5,
    Cancelled = 6
}

public class Visit
{
    [Key]
    public int Id { get; set; }

    [Required]
    public VisitStatus Status { get; set; } = VisitStatus.Pending;

    [Column("FinalQuote", TypeName = "decimal(18,2)")]
    public decimal? FinalQuote { get; set; }

    // Timestamp when the final quote was submitted. Needed to enforce the 30-minute grace period.
    public DateTime? FinalQuoteSubmittedAt { get; set; }

    [Required]
    public int ServiceRequestId { get; set; }

    [ForeignKey(nameof(ServiceRequestId))]
    public virtual ServiceRequest ServiceRequest { get; set; } = null!;

    [Required]
    public int ProposalId { get; set; }

    [ForeignKey(nameof(ProposalId))]
    public virtual Proposal Proposal { get; set; } = null!;

    // A visit can have one review after completion
    public virtual Review? Review { get; set; }
}
