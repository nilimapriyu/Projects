using BE.Models;

namespace BE.Services;

public interface IMenuService
{
    Task<IEnumerable<MenuItemDto>> GetByRestaurantIdAsync(Guid restaurantId, bool onlyAvailable = false);
    Task<MenuItemDto?> GetByIdAsync(Guid id);
    Task<MenuItemDto> CreateAsync(CreateMenuItemDto createMenuItemDto);
    Task<MenuItemDto?> UpdateAsync(Guid id, UpdateMenuItemDto updateMenuItemDto);
    Task<bool> DeleteAsync(Guid id);
}
