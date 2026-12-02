
using System.ComponentModel.DataAnnotations;
using TaskNest.API.DTOs;

namespace TaskNest.Tests.DTOs;

public class TaskDtoValidationTests
{
    // CREATE DTO: Valid title
    [Theory]
    [InlineData("AB")]
    [InlineData("Complete TaskNest testing")]
    public void CreateTaskDto_Valid_Title_Should_Pass(string title)
    {
        var dto = CreateValidDto();
        dto.Title = title;

        Assert.True(IsValid(dto));
    }

    // CREATE DTO: Invalid title
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("A")]
    public void CreateTaskDto_Invalid_Title_Should_Fail(string? title)
    {
        var dto = CreateValidDto();
        dto.Title = title!;

        Assert.False(IsValid(dto));
    }

    // CREATE DTO: Title exceeds 100 characters
    [Fact]
    public void CreateTaskDto_Title_Exceeding_MaxLength_Should_Fail()
    {
        var dto = CreateValidDto();
        dto.Title = new string('A', 101);

        Assert.False(IsValid(dto));
    }

    // CREATE DTO: Invalid priority
    [Theory]
    [InlineData("Urgent")]
    [InlineData("low")]
    [InlineData("")]
    public void CreateTaskDto_Invalid_Priority_Should_Fail(string priority)
    {
        var dto = CreateValidDto();
        dto.Priority = priority;

        Assert.False(IsValid(dto));
    }

    // CREATE DTO: Invalid status
    [Theory]
    [InlineData("Started")]
    [InlineData("pending")]
    [InlineData("")]
    public void CreateTaskDto_Invalid_Status_Should_Fail(string status)
    {
        var dto = CreateValidDto();
        dto.Status = status;

        Assert.False(IsValid(dto));
    }

    // UPDATE DTO: Invalid title
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("A")]
    public void UpdateTaskDto_Invalid_Title_Should_Fail(string? title)
    {
        var dto = new UpdateTaskDto
        {
            Title = title!,
            Priority = "Medium",
            Status = "Pending"
        };

        Assert.False(IsValid(dto));
    }

    private static CreateTaskDto CreateValidDto()
    {
        return new CreateTaskDto
        {
            Title = "Complete testing",
            Description = "Learn xUnit",
            Priority = "Medium",
            Status = "Pending",
            DueDate = DateTime.UtcNow.AddDays(1)
        };
    }

    private static bool IsValid(object dto)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(dto);

        return Validator.TryValidateObject(
            dto,
            context,
            results,
            validateAllProperties: true);
    }
}
