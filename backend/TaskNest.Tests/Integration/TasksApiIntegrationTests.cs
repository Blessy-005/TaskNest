using System.Net;
using System.Net.Http.Json;
using TaskNest.API.DTOs;

namespace TaskNest.Tests.Integration;

public class TasksApiIntegrationTests(TaskNestApiFactory factory)
    : IClassFixture<TaskNestApiFactory>, IAsyncLifetime
{
    private readonly HttpClient _client = factory.CreateClient();

    public Task InitializeAsync() => factory.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    private async Task<TaskResponseDto> PostSampleTaskAsync(
        string title = "Integration Task",
        string description = "End-to-end test",
        string priority = "Medium",
        string status = "Pending")
    {
        var dto = new CreateTaskDto
        {
            Title = title,
            Description = description,
            Priority = priority,
            Status = status,
            DueDate = new DateTime(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc)
        };

        var response = await _client.PostAsJsonAsync("/api/tasks", dto);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<TaskResponseDto>())!;
    }

    [Fact]
    public async Task GetAll_Returns_Ok_With_Empty_List_Initially()
    {
        // Act
        var response = await _client.GetAsync("/api/tasks");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var tasks = await response.Content.ReadFromJsonAsync<List<TaskResponseDto>>();
        Assert.NotNull(tasks);
        Assert.Empty(tasks);
    }

    [Fact]
    public async Task Post_Creates_Task_And_Returns_Created_With_Location()
    {
        // Arrange
        var dto = new CreateTaskDto
        {
            Title = "  Build Integration Suite  ",
            Description = "  Test real HTTP pipeline  ",
            Priority = "High",
            Status = "Pending",
            DueDate = new DateTime(2026, 12, 30, 0, 0, 0, DateTimeKind.Utc)
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/tasks", dto);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<TaskResponseDto>();
        Assert.NotNull(created);
        Assert.True(created.Id > 0);
        Assert.Equal("Build Integration Suite", created.Title);
        Assert.Equal("Test real HTTP pipeline", created.Description);
        Assert.NotNull(response.Headers.Location);
        Assert.EndsWith($"/api/Tasks/{created.Id}", response.Headers.Location.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_Returns_BadRequest_When_Payload_Is_Invalid()
    {
        // Arrange
        var invalidDto = new CreateTaskDto
        {
            Title = "A",
            Description = "Too short title",
            Priority = "Urgent",
            Status = "Pending",
            DueDate = DateTime.UtcNow.AddDays(1)
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/tasks", invalidDto);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetById_Returns_Ok_When_Task_Exists()
    {
        // Arrange
        var created = await PostSampleTaskAsync(title: "Find Me", priority: "High");

        // Act
        var response = await _client.GetAsync($"/api/tasks/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var fetched = await response.Content.ReadFromJsonAsync<TaskResponseDto>();
        Assert.NotNull(fetched);
        Assert.Equal(created.Id, fetched.Id);
        Assert.Equal("Find Me", fetched.Title);
        Assert.Equal("High", fetched.Priority);
    }

    [Fact]
    public async Task GetById_Returns_NotFound_When_Task_Does_Not_Exist()
    {
        // Act
        var response = await _client.GetAsync("/api/tasks/9999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_Supports_Search_Status_And_Priority_Query_Filters()
    {
        // Arrange
        await PostSampleTaskAsync("Deploy Backend", "Release API", "High", "InProgress");
        await PostSampleTaskAsync("Deploy Frontend", "Release UI", "Low", "InProgress");
        await PostSampleTaskAsync("Write Docs", "Release notes", "High", "Pending");

        // Act
        var response = await _client.GetAsync("/api/tasks?search=Deploy&status=InProgress&priority=High");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var tasks = await response.Content.ReadFromJsonAsync<List<TaskResponseDto>>();
        Assert.NotNull(tasks);
        var match = Assert.Single(tasks);
        Assert.Equal("Deploy Backend", match.Title);
    }

    [Fact]
    public async Task Put_Updates_Existing_Task_And_Returns_NoContent()
    {
        // Arrange
        var created = await PostSampleTaskAsync(title: "Before Update", status: "Pending");
        var updateDto = new UpdateTaskDto
        {
            Title = "After Update",
            Description = "Updated via PUT",
            Priority = "High",
            Status = "Completed",
            DueDate = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc)
        };

        // Act
        var putResponse = await _client.PutAsJsonAsync($"/api/tasks/{created.Id}", updateDto);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, putResponse.StatusCode);

        var getResponse = await _client.GetFromJsonAsync<TaskResponseDto>($"/api/tasks/{created.Id}");
        Assert.NotNull(getResponse);
        Assert.Equal("After Update", getResponse.Title);
        Assert.Equal("Completed", getResponse.Status);
        Assert.Equal("High", getResponse.Priority);
    }

    [Fact]
    public async Task Put_Returns_NotFound_When_Task_Does_Not_Exist()
    {
        // Arrange
        var updateDto = new UpdateTaskDto
        {
            Title = "Missing Task",
            Description = "Does not exist",
            Priority = "Medium",
            Status = "Pending",
            DueDate = DateTime.UtcNow.AddDays(1)
        };

        // Act
        var response = await _client.PutAsJsonAsync("/api/tasks/9999", updateDto);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_Removes_Task_And_Returns_NoContent()
    {
        // Arrange
        var created = await PostSampleTaskAsync(title: "Delete via HTTP");

        // Act
        var deleteResponse = await _client.DeleteAsync($"/api/tasks/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getResponse = await _client.GetAsync($"/api/tasks/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_Returns_NotFound_When_Task_Does_Not_Exist()
    {
        // Act
        var response = await _client.DeleteAsync("/api/tasks/9999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetDashboard_Returns_Accurate_Counts()
    {
        // Arrange
        await PostSampleTaskAsync("T1", status: "Pending");
        await PostSampleTaskAsync("T2", status: "InProgress");
        await PostSampleTaskAsync("T3", status: "Completed");
        await PostSampleTaskAsync("T4", status: "Completed");

        // Act
        var response = await _client.GetAsync("/api/tasks/dashboard");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var stats = await response.Content.ReadFromJsonAsync<DashboardStatisticsDto>();
        Assert.NotNull(stats);
        Assert.Equal(4, stats.TotalTasks);
        Assert.Equal(1, stats.PendingTasks);
        Assert.Equal(1, stats.InProgressTasks);
        Assert.Equal(2, stats.CompletedTasks);
    }
}
