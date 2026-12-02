using Microsoft.AspNetCore.Mvc;
using Moq;
using TaskNest.API.Controllers;
using TaskNest.API.DTOs;
using TaskNest.API.Services;

namespace TaskNest.Tests.Controllers;

public class TasksControllerTests
{
    private readonly Mock<ITaskService> _taskServiceMock;
    private readonly TasksController _controller;

    public TasksControllerTests()
    {
        _taskServiceMock = new Mock<ITaskService>();
        _controller = new TasksController(_taskServiceMock.Object);
    }

    private static TaskResponseDto MakeResponse(
        int id = 1,
        string title = "Mocked Task",
        string status = "Pending",
        string priority = "Medium") => new()
    {
        Id = id,
        Title = title,
        Description = "Mocked Description",
        Priority = priority,
        Status = status,
        DueDate = new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc),
        CreatedAt = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc)
    };

    [Fact]
    public async Task GetAll_Returns_Ok_With_Tasks_From_Service()
    {
        // Arrange
        var expected = new List<TaskResponseDto>
        {
            MakeResponse(1, "Task A"),
            MakeResponse(2, "Task B")
        };

        _taskServiceMock
            .Setup(s => s.GetAllAsync(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>()))
            .ReturnsAsync(expected);

        // Act
        var actionResult = await _controller.GetAll("Task", "Pending", "High");

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var tasks = Assert.IsType<List<TaskResponseDto>>(okResult.Value);
        Assert.Equal(2, tasks.Count);
        _taskServiceMock.Verify(s => s.GetAllAsync("Task", "Pending", "High"), Times.Once);
    }

    [Fact]
    public async Task GetById_Returns_Ok_When_Task_Exists()
    {
        // Arrange
        var expected = MakeResponse(id: 5, title: "Existing Task");
        _taskServiceMock
            .Setup(s => s.GetByIdAsync(5))
            .ReturnsAsync(expected);

        // Act
        var actionResult = await _controller.GetById(5);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var dto = Assert.IsType<TaskResponseDto>(okResult.Value);
        Assert.Equal(5, dto.Id);
        Assert.Equal("Existing Task", dto.Title);
        _taskServiceMock.Verify(s => s.GetByIdAsync(5), Times.Once);
    }

    [Fact]
    public async Task GetById_Returns_NotFound_When_Task_Does_Not_Exist()
    {
        // Arrange
        _taskServiceMock
            .Setup(s => s.GetByIdAsync(999))
            .ReturnsAsync((TaskResponseDto?)null);

        // Act
        var actionResult = await _controller.GetById(999);

        // Assert
        Assert.IsType<NotFoundObjectResult>(actionResult.Result);
        _taskServiceMock.Verify(s => s.GetByIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task Create_Returns_CreatedAtAction_With_Created_Task()
    {
        // Arrange
        var input = new CreateTaskDto
        {
            Title = "New Controller Task",
            Description = "Verify Moq",
            Priority = "High",
            Status = "Pending",
            DueDate = new DateTime(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc)
        };
        var created = MakeResponse(id: 10, title: "New Controller Task", priority: "High");

        _taskServiceMock
            .Setup(s => s.CreateAsync(It.Is<CreateTaskDto>(d => d.Title == "New Controller Task")))
            .ReturnsAsync(created);

        // Act
        var actionResult = await _controller.Create(input);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        Assert.Equal(nameof(TasksController.GetById), createdResult.ActionName);
        Assert.Equal(10, createdResult.RouteValues?["id"]);
        var dto = Assert.IsType<TaskResponseDto>(createdResult.Value);
        Assert.Equal(10, dto.Id);
        _taskServiceMock.Verify(s => s.CreateAsync(It.Is<CreateTaskDto>(d => d.Priority == "High")), Times.Once);
    }

    [Fact]
    public async Task Update_Returns_NoContent_When_Task_Exists()
    {
        // Arrange
        var dto = new UpdateTaskDto
        {
            Title = "Updated",
            Description = "Desc",
            Priority = "Low",
            Status = "Completed",
            DueDate = DateTime.UtcNow.AddDays(2)
        };

        _taskServiceMock
            .Setup(s => s.UpdateAsync(3, It.Is<UpdateTaskDto>(u => u.Status == "Completed")))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Update(3, dto);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _taskServiceMock.Verify(s => s.UpdateAsync(3, dto), Times.Once);
    }

    [Fact]
    public async Task Update_Returns_NotFound_When_Task_Does_Not_Exist()
    {
        // Arrange
        var dto = new UpdateTaskDto
        {
            Title = "Missing",
            Description = "Desc",
            Priority = "Medium",
            Status = "Pending",
            DueDate = DateTime.UtcNow.AddDays(2)
        };

        _taskServiceMock
            .Setup(s => s.UpdateAsync(404, It.IsAny<UpdateTaskDto>()))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Update(404, dto);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
        _taskServiceMock.Verify(s => s.UpdateAsync(404, dto), Times.Once);
    }

    [Fact]
    public async Task Delete_Returns_NoContent_When_Task_Exists()
    {
        // Arrange
        _taskServiceMock
            .Setup(s => s.DeleteAsync(7))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(7);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _taskServiceMock.Verify(s => s.DeleteAsync(7), Times.Once);
    }

    [Fact]
    public async Task Delete_Returns_NotFound_When_Task_Does_Not_Exist()
    {
        // Arrange
        _taskServiceMock
            .Setup(s => s.DeleteAsync(404))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Delete(404);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
        _taskServiceMock.Verify(s => s.DeleteAsync(404), Times.Once);
    }

    [Fact]
    public async Task GetDashboard_Returns_Ok_With_Statistics()
    {
        // Arrange
        var expected = new DashboardStatisticsDto
        {
            TotalTasks = 5,
            PendingTasks = 2,
            InProgressTasks = 1,
            CompletedTasks = 2
        };

        _taskServiceMock
            .Setup(s => s.GetDashboardAsync())
            .Returns(Task.FromResult(expected));

        // Act
        var actionResult = await _controller.GetDashboard();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var stats = Assert.IsType<DashboardStatisticsDto>(okResult.Value);
        Assert.Equal(5, stats.TotalTasks);
        Assert.Equal(2, stats.PendingTasks);
        Assert.Equal(1, stats.InProgressTasks);
        Assert.Equal(2, stats.CompletedTasks);
        _taskServiceMock.Verify(s => s.GetDashboardAsync(), Times.Once);
    }
}
