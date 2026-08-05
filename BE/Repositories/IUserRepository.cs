using BE.Entities;

namespace BE.Repositories;

public interface IUserRepository
{
    Task<UserEntity?> GetByIdAsync(Guid id);
    Task<UserEntity?> GetByEmailAsync(string email);
    Task<UserEntity> CreateAsync(UserEntity user);
    Task UpdateAsync(UserEntity user);
    Task AddDeliveryProfileAsync(DeliveryProfileEntity profile);
    Task<DeliveryProfileEntity?> GetDeliveryProfileAsync(Guid partnerId);
    Task<IEnumerable<UserEntity>> GetAllAsync();
}
