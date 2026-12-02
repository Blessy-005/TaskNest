using System.ComponentModel.DataAnnotations;
using TaskNest.API.Models;

namespace TaskNest.Tests.Models;

public class TaskItemValidationTests
{
    [Fact]
    public void Valid_TaskItem_Should_Pass_Validation()
    {
        var task = new TaskItem
        {
            Title = "Learn xUnit",
            Description = "Practice model testing",
            Priority = "High",
            Status = "Pending",
            DueDate = DateTime.UtcNow.AddDays(1)
        };

        Assert.True(IsValid(task));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Empty_Title_Should_Fail_Validation(string? title)
    {
        var task = new TaskItem { Title = title! };

        Assert.False(IsValid(task));
    }

    [Fact]
    public void Title_Exceeding_100_Characters_Should_Fail()
    {
        var task = new TaskItem
        {
            Title = new string('A', 101)
        };

        Assert.False(IsValid(task));
    }

    [Theory]
    [InlineData("Urgent")]
    [InlineData("low")]
    public void Invalid_Priority_Should_Fail(string priority)
    {
        var task = new TaskItem
        {
            Title = "Test task",
            Priority = priority
        };

        Assert.False(IsValid(task));
    }

    [Theory]
    [InlineData("Started")]
    [InlineData("pending")]
    public void Invalid_Status_Should_Fail(string status)
    {
        var task = new TaskItem
        {
            Title = "Test task",
            Status = status
        };

        Assert.False(IsValid(task));
    }

    private static bool IsValid(object model)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(model);

        return Validator.TryValidateObject(
            model,
            context,
            results,
            validateAllProperties: true);
    }
}