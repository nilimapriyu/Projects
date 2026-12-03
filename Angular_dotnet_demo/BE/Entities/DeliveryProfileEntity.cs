using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BE.Entities;

[Table("DeliveryProfiles")]
public class DeliveryProfileEntity
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid DeliveryPartnerId { get; set; }

    [ForeignKey(nameof(DeliveryPartnerId))]
    public UserEntity? DeliveryPartner { get; set; }

    [Required]
    [StringLength(50)]
    public string VehicleNumber { get; set; } = string.Empty;

    [Required]
    public bool IsAvailable { get; set; } = true;
}
