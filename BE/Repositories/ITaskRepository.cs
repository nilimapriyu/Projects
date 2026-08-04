using BE.Entities;

namespace BE.Repositories;

public interface ITaskRepository
{
    Task<IEnumerable<TaskEntity>> GetFilteredTasksAsync(string? search, string? category, string? priority);
    Task<TaskEntity?> GetByIdAsync(Guid id);
    Task<TaskEntity> CreateAsync(TaskEntity task);
    Task<TaskEntity?> UpdateAsync(TaskEntity task);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}
