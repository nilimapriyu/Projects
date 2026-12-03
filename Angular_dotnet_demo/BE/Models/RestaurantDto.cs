using System.ComponentModel.DataAnnotations;

namespace BE.Models;

public class RestaurantDto
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string CuisineType { get; set; } = string.Empty;
    public bool IsApproved { get; set; }
}

public class CreateRestaurantDto
{
    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    public string Address { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string CuisineType { get; set; } = string.Empty;
}
