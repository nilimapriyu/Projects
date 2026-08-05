using BE.Entities;

namespace BE.Repositories;

public interface IRestaurantRepository
{
    Task<RestaurantEntity?> GetByIdAsync(Guid id);
    Task<RestaurantEntity?> GetByOwnerIdAsync(Guid ownerId);
    Task<IEnumerable<RestaurantEntity>> GetAllAsync(bool includePending = false);
    Task<RestaurantEntity> CreateAsync(RestaurantEntity restaurant);
    Task<RestaurantEntity?> UpdateApprovalStatusAsync(Guid id, bool isApproved);
}
