using BE.Database;
using BE.Entities;
using Microsoft.EntityFrameworkCore;

namespace BE.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ZwigyDbContext _context;

    public UserRepository(ZwigyDbContext context)
    {
        _context = context;
    }

    public async Task<UserEntity?> GetByIdAsync(Guid id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<UserEntity?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower().Trim());
    }

    public async Task<UserEntity> CreateAsync(UserEntity user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task UpdateAsync(UserEntity user)
    {
        _context.Entry(user).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task AddDeliveryProfileAsync(DeliveryProfileEntity profile)
    {
        _context.DeliveryProfiles.Add(profile);
        await _context.SaveChangesAsync();
    }

    public async Task<DeliveryProfileEntity?> GetDeliveryProfileAsync(Guid partnerId)
    {
        return await _context.DeliveryProfiles.FirstOrDefaultAsync(dp => dp.DeliveryPartnerId == partnerId);
    }

    public async Task<IEnumerable<UserEntity>> GetAllAsync()
    {
        return await _context.Users.ToListAsync();
    }
}
