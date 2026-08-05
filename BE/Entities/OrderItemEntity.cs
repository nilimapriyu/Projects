using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BE.Entities;

[Table("OrderItems")]
public class OrderItemEntity
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid OrderId { get; set; }

    [ForeignKey(nameof(OrderId))]
    public OrderEntity? Order { get; set; }

    [Required]
    public Guid MenuItemId { get; set; }

    [ForeignKey(nameof(MenuItemId))]
    public MenuItemEntity? MenuItem { get; set; }

    [Required]
    public int Quantity { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }
}
