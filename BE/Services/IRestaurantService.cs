using BE.Models;

namespace BE.Services;

public interface IRestaurantService
{
    Task<IEnumerable<RestaurantDto>> GetAllAsync(bool includePending = false);
    Task<RestaurantDto?> GetByIdAsync(Guid id);
    Task<RestaurantDto?> GetByOwnerIdAsync(Guid ownerId);
    Task<RestaurantDto> CreateAsync(Guid ownerId, CreateRestaurantDto createRestaurantDto);
    Task<RestaurantDto?> ApproveRestaurantAsync(Guid id, bool isApproved);
}
