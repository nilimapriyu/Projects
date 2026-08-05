using BE.Database;
using BE.Entities;
using Microsoft.EntityFrameworkCore;

namespace BE.Repositories;

public class RestaurantRepository : IRestaurantRepository
{
    private readonly ZwigyDbContext _context;

    public RestaurantRepository(ZwigyDbContext context)
    {
        _context = context;
    }

    public async Task<RestaurantEntity?> GetByIdAsync(Guid id)
    {
        return await _context.Restaurants.Include(r => r.Owner).FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<RestaurantEntity?> GetByOwnerIdAsync(Guid ownerId)
    {
        return await _context.Restaurants.FirstOrDefaultAsync(r => r.OwnerId == ownerId);
    }

    public async Task<IEnumerable<RestaurantEntity>> GetAllAsync(bool includePending = false)
    {
        if (includePending)
        {
            return await _context.Restaurants.Include(r => r.Owner).OrderByDescending(r => r.CreatedAt).ToListAsync();
        }
        return await _context.Restaurants.Include(r => r.Owner).Where(r => r.IsApproved).OrderByDescending(r => r.CreatedAt).ToListAsync();
    }

    public async Task<RestaurantEntity> CreateAsync(RestaurantEntity restaurant)
    {
        _context.Restaurants.Add(restaurant);
        await _context.SaveChangesAsync();
        return restaurant;
    }

    public async Task<RestaurantEntity?> UpdateApprovalStatusAsync(Guid id, bool isApproved)
    {
        var restaurant = await _context.Restaurants.FindAsync(id);
        if (restaurant == null)
        {
            return null;
        }
        restaurant.IsApproved = isApproved;
        await _context.SaveChangesAsync();
        return restaurant;
    }
}
