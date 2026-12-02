namespace TaskNest.Tests.DTOs;

public class TaskTitleValidationTests
{
    // Test valid titles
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

    // Test invalid titles
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Task_Title_Should_Be_Invalid(string? title)
    {
        // Arrange
        var taskTitle = title;

        // Act
        var isValid = !string.IsNullOrWhiteSpace(taskTitle);

        // Assert
        Assert.False(isValid);
    }
}
