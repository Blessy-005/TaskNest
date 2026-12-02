
namespace TaskNest.Tests.DTOs;

public class TaskTitleValidationTests
{
    [Theory]
    [InlineData("Learn xUnit")]
    [InlineData("Build TaskNest")]
    [InlineData("Write unit tests")]
    public void Task_Title_Should_Not_Be_Empty(string title)
    {
        // Arrange
        var taskTitle = title;

        // Act
        var isValid = !string.IsNullOrWhiteSpace(taskTitle);

        // Assert
        Assert.True(isValid);
    }
}
