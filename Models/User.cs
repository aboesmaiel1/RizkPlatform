using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RizkPlatform.Models;

public enum UserRole
{
    Customer = 1,
    Provider = 2,
    Admin = 3
}

public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    public UserRole Role { get; set; }

    [StringLength(255)]
    public string Location { get; set; } = string.Empty;

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public bool IsVerified { get; set; } = false;

    public int StrikesCount { get; set; } = 0;

    public bool IsBanned => StrikesCount >= 3;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public virtual Wallet? Wallet { get; set; }
    
    public virtual ProviderProfile? ProviderProfile { get; set; }

    // Service requests created by this user (as Customer)
    public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

    // Proposals submitted by this user (as Provider)
    public virtual ICollection<Proposal> Proposals { get; set; } = new List<Proposal>();

    // Strikes received by this user (as Provider)
    public virtual ICollection<Strike> Strikes { get; set; } = new List<Strike>();

    // Notifications sent to this user
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    // Audit logs of actions executed by this admin user
    [InverseProperty("Admin")]
    public virtual ICollection<AuditLog> AdminAuditLogs { get; set; } = new List<AuditLog>();

    // Audit logs targeting this user
    [InverseProperty("TargetUser")]
    public virtual ICollection<AuditLog> TargetUserAuditLogs { get; set; } = new List<AuditLog>();
}
