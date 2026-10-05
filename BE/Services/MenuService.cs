using BE.Entities;
using BE.Models;
using BE.Repositories;

namespace BE.Services;

public class MenuService : IMenuService
{
    private readonly IMenuRepository _menuRepository;

    public MenuService(IMenuRepository menuRepository)
    {
        _menuRepository = menuRepository;
    }

    public async Task<IEnumerable<MenuItemDto>> GetByRestaurantIdAsync(Guid restaurantId, bool onlyAvailable = false)
    {
        var entities = await _menuRepository.GetByRestaurantIdAsync(restaurantId, onlyAvailable);
        return entities.Select(MapToDto);
    }

    public async Task<MenuItemDto?> GetByIdAsync(Guid id)
    {
        var entity = await _menuRepository.GetByIdAsync(id);
        return entity == null ? null : MapToDto(entity);
    }

    public async Task<MenuItemDto> CreateAsync(CreateMenuItemDto createMenuItemDto)
    {
        var item = new MenuItemEntity
        {
            Id = Guid.NewGuid(),
            RestaurantId = createMenuItemDto.RestaurantId,
            Name = createMenuItemDto.Name.Trim(),
            Description = (createMenuItemDto.Description ?? string.Empty).Trim(),
            Price = createMenuItemDto.Price,
            IsAvailable = true,
            Category = createMenuItemDto.Category,
            IsVeg = createMenuItemDto.IsVeg,
            ImageUrl = createMenuItemDto.ImageUrl
        };

        var created = await _menuRepository.CreateAsync(item);
        return MapToDto(created);
    }

    public async Task<MenuItemDto?> UpdateAsync(Guid id, UpdateMenuItemDto updateMenuItemDto)
    {
        var existing = await _menuRepository.GetByIdAsync(id);
        if (existing == null)
        {
            return null;
        }

        if (updateMenuItemDto.Name != null)
        {
            existing.Name = updateMenuItemDto.Name.Trim();
        }
        if (updateMenuItemDto.Description != null)
        {
            existing.Description = updateMenuItemDto.Description.Trim();
        }
        if (updateMenuItemDto.Price.HasValue)
        {
            existing.Price = updateMenuItemDto.Price.Value;
        }
        if (updateMenuItemDto.IsAvailable.HasValue)
        {
            existing.IsAvailable = updateMenuItemDto.IsAvailable.Value;
        }
        if (updateMenuItemDto.Category != null)
        {
            existing.Category = updateMenuItemDto.Category.Trim();
        }
        if (updateMenuItemDto.IsVeg.HasValue)
        {
            existing.IsVeg = updateMenuItemDto.IsVeg.Value;
        }
        if (updateMenuItemDto.ImageUrl != null)
        {
            existing.ImageUrl = updateMenuItemDto.ImageUrl.Trim();
        }
        if (updateMenuItemDto.IsBestSeller.HasValue)
        {
            existing.IsBestSeller = updateMenuItemDto.IsBestSeller.Value;
        }

        var updated = await _menuRepository.UpdateAsync(existing);
        return updated == null ? null : MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _menuRepository.DeleteAsync(id);
    }

    private static MenuItemDto MapToDto(MenuItemEntity entity)
    {
        return new MenuItemDto
        {
            Id = entity.Id,
            RestaurantId = entity.RestaurantId,
            Name = entity.Name,
            Description = entity.Description,
            Price = entity.Price,
            IsAvailable = entity.IsAvailable,
            Category = entity.Category,
            IsVeg = entity.IsVeg,
            ImageUrl = entity.ImageUrl,
            IsBestSeller = entity.IsBestSeller
        };
    }
}
