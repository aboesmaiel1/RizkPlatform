using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RizkPlatform.Models;

public enum ServiceRequestStatus
{
    Open_For_Bidding = 1,
    Provider_Assigned = 2,
    Completed = 3,
    Cancelled = 4
}

public class ServiceRequest
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Image { get; set; }

    [Required]
    public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.Open_For_Bidding;

    [Required]
    [StringLength(255)]
    public string Location { get; set; } = string.Empty;

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    [Required]
    public int CustomerId { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public virtual User Customer { get; set; } = null!;

    [Required]
    public int CategoryId { get; set; }

    [ForeignKey(nameof(CategoryId))]
    public virtual Category Category { get; set; } = null!;

    // Proposals submitted by providers for this request
    public virtual ICollection<Proposal> Proposals { get; set; } = new List<Proposal>();

    // Visits created for this request (enables reassignment and dispute handling history)
    public virtual ICollection<Visit> Visits { get; set; } = new List<Visit>();
}
