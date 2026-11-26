using Microsoft.EntityFrameworkCore;
using TaskNest.API.Data;
using TaskNest.API.DTOs;
using TaskNest.API.Models;

namespace TaskNest.API.Services;

public class TaskService(AppDbContext context) : ITaskService
{
    public async Task<List<TaskResponseDto>> GetAllAsync(
        string? search, string? status, string? priority)
    {
        IQueryable<TaskItem> query = context.Tasks.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(task =>
                task.Title.Contains(term) || task.Description.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(task => task.Status == status);

        if (!string.IsNullOrWhiteSpace(priority))
            query = query.Where(task => task.Priority == priority);

        return await query
            .OrderByDescending(task => task.CreatedAt)
            .Select(task => ToDto(task))
            .ToListAsync();
    }

    public async Task<TaskResponseDto?> GetByIdAsync(int id)
    {
        var task = await context.Tasks.AsNoTracking()
            .FirstOrDefaultAsync(task => task.Id == id);

        return task is null ? null : ToDto(task);
    }

    public async Task<TaskResponseDto> CreateAsync(CreateTaskDto dto)
    {
        var task = new TaskItem
        {
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            Priority = dto.Priority,
            Status = dto.Status,
            DueDate = dto.DueDate,
            CreatedAt = DateTime.UtcNow
        };

        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        return ToDto(task);
    }

    public async Task<bool> UpdateAsync(int id, UpdateTaskDto dto)
    {
        var task = await context.Tasks.FindAsync(id);
        if (task is null) return false;

        task.Title = dto.Title.Trim();
        task.Description = dto.Description.Trim();
        task.Priority = dto.Priority;
        task.Status = dto.Status;
        task.DueDate = dto.DueDate;

        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await context.Tasks.FindAsync(id);
        if (task is null) return false;

        context.Tasks.Remove(task);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<DashboardStatisticsDto> GetDashboardAsync()
    {
        var tasks = context.Tasks.AsNoTracking();

        return new DashboardStatisticsDto
        {
            TotalTasks = await tasks.CountAsync(),
            PendingTasks = await tasks.CountAsync(task => task.Status == "Pending"),
            InProgressTasks = await tasks.CountAsync(task => task.Status == "InProgress"),
            CompletedTasks = await tasks.CountAsync(task => task.Status == "Completed")
        };
    }

    private static TaskResponseDto ToDto(TaskItem task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        Priority = task.Priority,
        Status = task.Status,
        DueDate = task.DueDate,
        CreatedAt = task.CreatedAt
    };
}
