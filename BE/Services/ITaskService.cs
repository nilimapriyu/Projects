using BE.Models;

namespace BE.Services;

public interface ITaskService
{
    Task<IEnumerable<TaskDto>> GetFilteredTasksAsync(string? search, string? category, string? priority);
    Task<TaskDto?> GetByIdAsync(Guid id);
    Task<TaskDto> CreateAsync(CreateTaskDto createTaskDto);
    Task<TaskDto?> UpdateAsync(Guid id, UpdateTaskDto updateTaskDto);
    Task<bool> DeleteAsync(Guid id);
}
