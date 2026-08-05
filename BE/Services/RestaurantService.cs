using BE.Entities;
using BE.Models;
using BE.Repositories;

namespace BE.Services;

public class RestaurantService : IRestaurantService
{
    private readonly IRestaurantRepository _restaurantRepository;

    public RestaurantService(IRestaurantRepository restaurantRepository)
    {
        _restaurantRepository = restaurantRepository;
    }

    public async Task<IEnumerable<RestaurantDto>> GetAllAsync(bool includePending = false)
    {
        var entities = await _restaurantRepository.GetAllAsync(includePending);
        return entities.Select(MapToDto);
    }

    public async Task<RestaurantDto?> GetByIdAsync(Guid id)
    {
        var entity = await _restaurantRepository.GetByIdAsync(id);
        return entity == null ? null : MapToDto(entity);
    }

    public async Task<RestaurantDto?> GetByOwnerIdAsync(Guid ownerId)
    {
        var entity = await _restaurantRepository.GetByOwnerIdAsync(ownerId);
        return entity == null ? null : MapToDto(entity);
    }

    public async Task<RestaurantDto> CreateAsync(Guid ownerId, CreateRestaurantDto createRestaurantDto)
    {
        var restaurant = new RestaurantEntity
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            Name = createRestaurantDto.Name.Trim(),
            Address = createRestaurantDto.Address.Trim(),
            CuisineType = createRestaurantDto.CuisineType.Trim(),
            IsApproved = false,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _restaurantRepository.CreateAsync(restaurant);
        return MapToDto(created);
    }

    public async Task<RestaurantDto?> ApproveRestaurantAsync(Guid id, bool isApproved)
    {
        var updated = await _restaurantRepository.UpdateApprovalStatusAsync(id, isApproved);
        return updated == null ? null : MapToDto(updated);
    }

    private static RestaurantDto MapToDto(RestaurantEntity entity)
    {
        return new RestaurantDto
        {
            Id = entity.Id,
            OwnerId = entity.OwnerId,
            Name = entity.Name,
            Address = entity.Address,
            CuisineType = entity.CuisineType,
            IsApproved = entity.IsApproved
        };
    }
}
