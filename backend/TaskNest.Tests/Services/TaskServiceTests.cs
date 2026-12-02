using Microsoft.EntityFrameworkCore;
using TaskNest.API.DTOs;
using TaskNest.API.Models;
using TaskNest.API.Services;
using TaskNest.Tests.Helpers;

namespace TaskNest.Tests.Services;

public class TaskServiceTests
{
    private static TaskItem MakeTask(
        string title = "Sample Task",
        string description = "Sample Description",
        string priority = "Medium",
        string status = "Pending",
        DateTime? dueDate = null,
        DateTime? createdAt = null) => new()
    {
        Title = title,
        Description = description,
        Priority = priority,
        Status = status,
        DueDate = dueDate ?? new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc),
        CreatedAt = createdAt ?? DateTime.UtcNow
    };

    private static async Task SeedAsync(SqliteTestDb db, params TaskItem[] items)
    {
        db.Context.Tasks.AddRange(items);
        await db.Context.SaveChangesAsync();
        db.Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task GetAllAsync_Returns_Empty_List_When_No_Tasks_Exist()
    {
        // Arrange
        using var db = new SqliteTestDb();
        var service = new TaskService(db.Context);

        // Act
        var result = await service.GetAllAsync(null, null, null);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllAsync_Returns_All_Tasks_Ordered_By_CreatedAt_Descending()
    {
        // Arrange
        using var db = new SqliteTestDb();
        var baseTime = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
        await SeedAsync(
            db,
            MakeTask(title: "Oldest", createdAt: baseTime),
            MakeTask(title: "Middle", createdAt: baseTime.AddHours(1)),
            MakeTask(title: "Newest", createdAt: baseTime.AddHours(2)));

        var service = new TaskService(db.Context);

        // Act
        var result = await service.GetAllAsync(null, null, null);

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal(["Newest", "Middle", "Oldest"], result.Select(t => t.Title).ToArray());
    }

    [Fact]
    public async Task GetAllAsync_Filters_By_Search_In_Title()
    {
        // Arrange
        using var db = new SqliteTestDb();
        await SeedAsync(
            db,
            MakeTask(title: "Write SQLite tests", description: "Backend task"),
            MakeTask(title: "Build Angular form", description: "Frontend task"));

        var service = new TaskService(db.Context);

        // Act
        var result = await service.GetAllAsync("  SQLite  ", null, null);

        // Assert
        var task = Assert.Single(result);
        Assert.Equal("Write SQLite tests", task.Title);
    }

    [Fact]
    public async Task GetAllAsync_Filters_By_Search_In_Description()
    {
        // Arrange
        using var db = new SqliteTestDb();
        await SeedAsync(
            db,
            MakeTask(title: "Task One", description: "Verify Entity Framework queries"),
            MakeTask(title: "Task Two", description: "Style navigation bar"));

        var service = new TaskService(db.Context);

        // Act
        var result = await service.GetAllAsync("Entity Framework", null, null);

        // Assert
        var task = Assert.Single(result);
        Assert.Equal("Task One", task.Title);
    }

    [Fact]
    public async Task GetAllAsync_Filters_By_Status()
    {
        // Arrange
        using var db = new SqliteTestDb();
        await SeedAsync(
            db,
            MakeTask(title: "Pending Task", status: "Pending"),
            MakeTask(title: "Active Task", status: "InProgress"),
            MakeTask(title: "Done Task", status: "Completed"));

        var service = new TaskService(db.Context);

        // Act
        var result = await service.GetAllAsync(null, "InProgress", null);

        // Assert
        var task = Assert.Single(result);
        Assert.Equal("Active Task", task.Title);
        Assert.Equal("InProgress", task.Status);
    }

    [Fact]
    public async Task GetAllAsync_Filters_By_Priority()
    {
        // Arrange
        using var db = new SqliteTestDb();
        await SeedAsync(
            db,
            MakeTask(title: "Low Task", priority: "Low"),
            MakeTask(title: "High Task", priority: "High"));

        var service = new TaskService(db.Context);

        // Act
        var result = await service.GetAllAsync(null, null, "High");

        // Assert
        var task = Assert.Single(result);
        Assert.Equal("High Task", task.Title);
        Assert.Equal("High", task.Priority);
    }

    [Fact]
    public async Task GetAllAsync_Combines_Search_Status_And_Priority_Filters()
    {
        // Arrange
        using var db = new SqliteTestDb();
        await SeedAsync(
            db,
            MakeTask(title: "Deploy API", description: "Production release", status: "InProgress", priority: "High"),
            MakeTask(title: "Deploy UI", description: "Production release", status: "Pending", priority: "High"),
            MakeTask(title: "Deploy Docs", description: "Production release", status: "InProgress", priority: "Low"),
            MakeTask(title: "Refactor Service", description: "Clean code", status: "InProgress", priority: "High"));

        var service = new TaskService(db.Context);

        // Act
        var result = await service.GetAllAsync("Deploy", "InProgress", "High");

        // Assert
        var task = Assert.Single(result);
        Assert.Equal("Deploy API", task.Title);
    }

    [Fact]
    public async Task GetByIdAsync_Returns_Task_When_Id_Exists()
    {
        // Arrange
        using var db = new SqliteTestDb();
        var dueDate = new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc);
        var seeded = MakeTask(
            title: "Inspect DbContext",
            description: "Check DbSet mapping",
            priority: "High",
            status: "InProgress",
            dueDate: dueDate);
        await SeedAsync(db, seeded);

        var service = new TaskService(db.Context);

        // Act
        var result = await service.GetByIdAsync(seeded.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(seeded.Id, result.Id);
        Assert.Equal("Inspect DbContext", result.Title);
        Assert.Equal("Check DbSet mapping", result.Description);
        Assert.Equal("High", result.Priority);
        Assert.Equal("InProgress", result.Status);
        Assert.Equal(dueDate, result.DueDate);
    }

    [Fact]
    public async Task GetByIdAsync_Returns_Null_When_Id_Does_Not_Exist()
    {
        // Arrange
        using var db = new SqliteTestDb();
        var service = new TaskService(db.Context);

        // Act
        var result = await service.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_Persists_Task_Trims_Text_And_Returns_Generated_Id()
    {
        // Arrange
        using var db = new SqliteTestDb();
        var service = new TaskService(db.Context);
        var dueDate = new DateTime(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc);

        var dto = new CreateTaskDto
        {
            Title = "   Create integration tests   ",
            Description = "   Use SQLite in-memory database   ",
            Priority = "High",
            Status = "Pending",
            DueDate = dueDate
        };

        // Act
        var created = await service.CreateAsync(dto);

        // Assert
        Assert.True(created.Id > 0);
        Assert.Equal("Create integration tests", created.Title);
        Assert.Equal("Use SQLite in-memory database", created.Description);
        Assert.Equal("High", created.Priority);
        Assert.Equal("Pending", created.Status);
        Assert.Equal(dueDate, created.DueDate);

        using var verifyContext = db.CreateContext();
        var persisted = await verifyContext.Tasks.AsNoTracking().SingleAsync();
        Assert.Equal(created.Id, persisted.Id);
        Assert.Equal("Create integration tests", persisted.Title);
        Assert.Equal("Use SQLite in-memory database", persisted.Description);
    }

    [Fact]
    public async Task UpdateAsync_Updates_Existing_Task_And_Persists_Trimmed_Values()
    {
        // Arrange
        using var db = new SqliteTestDb();
        var seeded = MakeTask(title: "Initial", description: "Old desc", priority: "Low", status: "Pending");
        await SeedAsync(db, seeded);

        var service = new TaskService(db.Context);
        var newDueDate = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc);
        var dto = new UpdateTaskDto
        {
            Title = "  Updated Title  ",
            Description = "  Updated Description  ",
            Priority = "High",
            Status = "Completed",
            DueDate = newDueDate
        };

        // Act
        var updated = await service.UpdateAsync(seeded.Id, dto);

        // Assert
        Assert.True(updated);

        using var verifyContext = db.CreateContext();
        var persisted = await verifyContext.Tasks.AsNoTracking().SingleAsync(t => t.Id == seeded.Id);
        Assert.Equal("Updated Title", persisted.Title);
        Assert.Equal("Updated Description", persisted.Description);
        Assert.Equal("High", persisted.Priority);
        Assert.Equal("Completed", persisted.Status);
        Assert.Equal(newDueDate, persisted.DueDate);
    }

    [Fact]
    public async Task UpdateAsync_Returns_False_When_Id_Does_Not_Exist()
    {
        // Arrange
        using var db = new SqliteTestDb();
        var service = new TaskService(db.Context);
        var dto = new UpdateTaskDto
        {
            Title = "Missing Task",
            Description = "Does not exist",
            Priority = "Medium",
            Status = "Pending",
            DueDate = DateTime.UtcNow.AddDays(1)
        };

        // Act
        var updated = await service.UpdateAsync(404, dto);

        // Assert
        Assert.False(updated);
    }

    [Fact]
    public async Task DeleteAsync_Removes_Existing_Task_From_Database()
    {
        // Arrange
        using var db = new SqliteTestDb();
        var seeded = MakeTask(title: "Delete Me");
        await SeedAsync(db, seeded);

        var service = new TaskService(db.Context);

        // Act
        var deleted = await service.DeleteAsync(seeded.Id);

        // Assert
        Assert.True(deleted);

        using var verifyContext = db.CreateContext();
        var exists = await verifyContext.Tasks.AnyAsync(t => t.Id == seeded.Id);
        Assert.False(exists);
    }

    [Fact]
    public async Task DeleteAsync_Returns_False_When_Id_Does_Not_Exist()
    {
        // Arrange
        using var db = new SqliteTestDb();
        var service = new TaskService(db.Context);

        // Act
        var deleted = await service.DeleteAsync(404);

        // Assert
        Assert.False(deleted);
    }

    [Fact]
    public async Task GetDashboardAsync_Returns_Zero_Counts_When_Database_Is_Empty()
    {
        // Arrange
        using var db = new SqliteTestDb();
        var service = new TaskService(db.Context);

        // Act
        var stats = await service.GetDashboardAsync();

        // Assert
        Assert.Equal(0, stats.TotalTasks);
        Assert.Equal(0, stats.PendingTasks);
        Assert.Equal(0, stats.InProgressTasks);
        Assert.Equal(0, stats.CompletedTasks);
    }

    [Fact]
    public async Task GetDashboardAsync_Returns_Accurate_Counts_By_Status()
    {
        // Arrange
        using var db = new SqliteTestDb();
        await SeedAsync(
            db,
            MakeTask(title: "P1", status: "Pending"),
            MakeTask(title: "P2", status: "Pending"),
            MakeTask(title: "I1", status: "InProgress"),
            MakeTask(title: "C1", status: "Completed"),
            MakeTask(title: "C2", status: "Completed"),
            MakeTask(title: "C3", status: "Completed"));

        var service = new TaskService(db.Context);

        // Act
        var stats = await service.GetDashboardAsync();

        // Assert
        Assert.Equal(6, stats.TotalTasks);
        Assert.Equal(2, stats.PendingTasks);
        Assert.Equal(1, stats.InProgressTasks);
        Assert.Equal(3, stats.CompletedTasks);
    }
}
