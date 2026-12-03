using BE.Entities;

namespace BE.Repositories;

public interface IMenuRepository
{
    Task<IEnumerable<MenuItemEntity>> GetByRestaurantIdAsync(Guid restaurantId, bool onlyAvailable = false);
    Task<MenuItemEntity?> GetByIdAsync(Guid id);
    Task<MenuItemEntity> CreateAsync(MenuItemEntity item);
    Task<MenuItemEntity?> UpdateAsync(MenuItemEntity item);
    Task<bool> DeleteAsync(Guid id);
}
