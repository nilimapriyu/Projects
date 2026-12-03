using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BE.Common;

namespace BE.Entities;

[Table("Orders")]
public class OrderEntity
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid CustomerId { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public UserEntity? Customer { get; set; }

    [Required]
    public Guid RestaurantId { get; set; }

    [ForeignKey(nameof(RestaurantId))]
    public RestaurantEntity? Restaurant { get; set; }

    public Guid? DeliveryPartnerId { get; set; }

    [ForeignKey(nameof(DeliveryPartnerId))]
    public UserEntity? DeliveryPartner { get; set; }

    [Required]
    public OrderStatus Status { get; set; } = OrderStatus.Placed;

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [Required]
    [StringLength(250)]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<OrderItemEntity> Items { get; set; } = new List<OrderItemEntity>();
}
