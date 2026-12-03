using System.ComponentModel.DataAnnotations;

namespace BE.Models;

public class MenuItemDto
{
    public Guid Id { get; set; }
    public Guid RestaurantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; }
    public string Category {get; set;} = "main Course";
    public bool IsVeg {get  ; set;} = true;
   public string? ImageUrl {get; set;}
   public bool IsBestSeller {get; set;}
}

public class CreateMenuItemDto
{
    [Required]
    public Guid RestaurantId { get; set; }

    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(0.01, 10000.00)]
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public bool IsVeg {get; set;} = true;
    public string? ImageUrl {get; set;}
    
}

public class UpdateMenuItemDto
{
    [StringLength(150, MinimumLength = 3)]
    public string? Name { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(0.01, 10000.00)]
    public decimal? Price { get; set; }

    public bool? IsAvailable { get; set; }

    [StringLength(50)]
    public string? Category { get; set; }

    public bool? IsVeg { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    public bool? IsBestSeller { get; set; }
}
