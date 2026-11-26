using TaskNest.API.DTOs;

namespace TaskNest.API.Services;

public interface ITaskService
{
    Task<List<TaskResponseDto>> GetAllAsync(string? search, string? status, string? priority);
    Task<TaskResponseDto?> GetByIdAsync(int id);
    Task<TaskResponseDto> CreateAsync(CreateTaskDto dto);
    Task<bool> UpdateAsync(int id, UpdateTaskDto dto);
    Task<bool> DeleteAsync(int id);
    Task<DashboardStatisticsDto> GetDashboardAsync();
}
