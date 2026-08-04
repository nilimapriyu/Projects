using BE.Entities;
using BE.Models;
using BE.Repositories;

namespace BE.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TaskDto>> GetFilteredTasksAsync(string? search, string? category, string? priority)
    {
        var entities = await _repository.GetFilteredTasksAsync(search, category, priority);
        return entities.Select(MapToDto);
    }

    public async Task<TaskDto?> GetByIdAsync(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? null : MapToDto(entity);
    }

    public async Task<TaskDto> CreateAsync(CreateTaskDto createTaskDto)
    {
        var entity = new TaskEntity
        {
            Id = Guid.NewGuid(),
            Title = createTaskDto.Title.Trim(),
            Description = (createTaskDto.Description ?? string.Empty).Trim(),
            Status = createTaskDto.Status.ToLower().Trim(),
            Priority = createTaskDto.Priority.ToLower().Trim(),
            Category = createTaskDto.Category.ToLower().Trim(),
            DueDate = createTaskDto.DueDate,
            CreatedAt = DateTime.UtcNow
        };

        var createdEntity = await _repository.CreateAsync(entity);
        return MapToDto(createdEntity);
    }

    public async Task<TaskDto?> UpdateAsync(Guid id, UpdateTaskDto updateTaskDto)
    {
        var existingEntity = await _repository.GetByIdAsync(id);
        if (existingEntity == null)
        {
            return null;
        }

        if (updateTaskDto.Title != null)
        {
            existingEntity.Title = updateTaskDto.Title.Trim();
        }
        if (updateTaskDto.Description != null)
        {
            existingEntity.Description = updateTaskDto.Description.Trim();
        }
        if (updateTaskDto.Status != null)
        {
            existingEntity.Status = updateTaskDto.Status.ToLower().Trim();
        }
        if (updateTaskDto.Priority != null)
        {
            existingEntity.Priority = updateTaskDto.Priority.ToLower().Trim();
        }
        if (updateTaskDto.Category != null)
        {
            existingEntity.Category = updateTaskDto.Category.ToLower().Trim();
        }
        if (updateTaskDto.DueDate.HasValue)
        {
            existingEntity.DueDate = updateTaskDto.DueDate.Value;
        }

        var updatedEntity = await _repository.UpdateAsync(existingEntity);
        return updatedEntity == null ? null : MapToDto(updatedEntity);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _repository.DeleteAsync(id);
    }

    private static TaskDto MapToDto(TaskEntity entity)
    {
        return new TaskDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            Status = entity.Status,
            Priority = entity.Priority,
            Category = entity.Category,
            DueDate = entity.DueDate,
            CreatedAt = entity.CreatedAt
        };
    }
}
