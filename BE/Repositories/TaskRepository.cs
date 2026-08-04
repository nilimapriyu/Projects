using BE.Database;
using BE.Entities;
using Microsoft.EntityFrameworkCore;

namespace BE.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly SolarFlowDbContext _context;

    public TaskRepository(SolarFlowDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TaskEntity>> GetFilteredTasksAsync(string? search, string? category, string? priority)
    {
        var query = _context.Tasks.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(t => t.Title.ToLower().Contains(searchLower) || t.Description.ToLower().Contains(searchLower));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(t => t.Category == category);
        }

        if (!string.IsNullOrWhiteSpace(priority))
        {
            query = query.Where(t => t.Priority == priority);
        }

        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }

    public async Task<TaskEntity?> GetByIdAsync(Guid id)
    {
        return await _context.Tasks.FindAsync(id);
    }

    public async Task<TaskEntity> CreateAsync(TaskEntity task)
    {
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<TaskEntity?> UpdateAsync(TaskEntity task)
    {
        _context.Entry(task).State = EntityState.Modified;
        try
        {
            await _context.SaveChangesAsync();
            return task;
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await ExistsAsync(task.Id))
            {
                return null;
            }
            throw;
        }
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
        {
            return false;
        }

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Tasks.AnyAsync(e => e.Id == id);
    }
}
