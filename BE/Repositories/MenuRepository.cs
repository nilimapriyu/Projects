using BE.Database;
using BE.Entities;
using Microsoft.EntityFrameworkCore;

namespace BE.Repositories;

public class MenuRepository : IMenuRepository
{
    private readonly ZwigyDbContext _context;

    public MenuRepository(ZwigyDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MenuItemEntity>> GetByRestaurantIdAsync(Guid restaurantId, bool onlyAvailable = false)
    {
        var query = _context.MenuItems.Where(m => m.RestaurantId == restaurantId);
        if (onlyAvailable)
        {
            query = query.Where(m => m.IsAvailable);
        }
        return await query.OrderBy(m => m.Name).ToListAsync();
    }

    public async Task<MenuItemEntity?> GetByIdAsync(Guid id)
    {
        return await _context.MenuItems.FindAsync(id);
    }

    public async Task<MenuItemEntity> CreateAsync(MenuItemEntity item)
    {
        _context.MenuItems.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task<MenuItemEntity?> UpdateAsync(MenuItemEntity item)
    {
        _context.Entry(item).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var item = await _context.MenuItems.FindAsync(id);
        if (item == null)
        {
            return false;
        }
        _context.MenuItems.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }
}
