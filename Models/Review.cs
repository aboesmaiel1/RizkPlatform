using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RizkPlatform.Models;

public class Review
{
    [Key]
    public int Id { get; set; }

    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    [Required]
    [StringLength(1000)]
    public string Comment { get; set; } = string.Empty;

    [Required]
    public int VisitId { get; set; }

    [ForeignKey(nameof(VisitId))]
    public virtual Visit Visit { get; set; } = null!;
}
