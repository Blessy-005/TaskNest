using Microsoft.AspNetCore.Mvc;
using TaskNest.API.DTOs;
using TaskNest.API.Services;

namespace TaskNest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController(ITaskService taskService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TaskResponseDto>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] string? status,
        [FromQuery] string? priority)
    {
        var tasks = await taskService.GetAllAsync(search, status, priority);
        return Ok(tasks);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskResponseDto>> GetById(int id)
    {
        var task = await taskService.GetByIdAsync(id);
        return task is null ? NotFound(new { message = "Task not found." }) : Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskResponseDto>> Create(CreateTaskDto dto)
    {
        var created = await taskService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateTaskDto dto)
    {
        var updated = await taskService.UpdateAsync(id, dto);
        return updated ? NoContent() : NotFound(new { message = "Task not found." });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await taskService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound(new { message = "Task not found." });
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardStatisticsDto>> GetDashboard()
    {
        return Ok(await taskService.GetDashboardAsync());
    }
}
