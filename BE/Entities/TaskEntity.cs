using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BE.Entities;

[Table("Tasks")]
public class TaskEntity
{
    [Key]
    [Required]
    public Guid Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = string.Empty; // todo, in-progress, review, done

    [Required]
    [StringLength(50)]
    public string Priority { get; set; } = string.Empty; // low, medium, high

    [Required]
    [StringLength(50)]
    public string Category { get; set; } = string.Empty; // work, personal, design, dev

    [Required]
    public DateTime DueDate { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
