using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BE.Entities;

[Table("MenuItems")]
public class MenuItemEntity
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid RestaurantId { get; set; }

    [ForeignKey(nameof(RestaurantId))]
    public RestaurantEntity? Restaurant { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Required]
    public bool IsAvailable { get; set; } = true;
}
