using System.ComponentModel.DataAnnotations;
using TaskNest.API.DTOs;

namespace TaskNest.Tests.DTOs;

public class CreateTaskDtoValidationTests
{
    [Fact]
    public void Valid_CreateTaskDto_Should_Pass_Validation()
    {
        // Arrange
        var dto = new CreateTaskDto
        {
            Title = "Complete testing",
            Description = "Learn xUnit basics",
            Priority = "High",
            Status = "Pending",
            DueDate = DateTime.UtcNow.AddDays(1)
        };

        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(dto);

        // Act
        var isValid = Validator.TryValidateObject(
            dto,
            validationContext,
            validationResults,
            validateAllProperties: true);

        // Assert
        Assert.True(isValid);
        Assert.Empty(validationResults);
        Assert.Equal("Complete testing", dto.Title);
    }
}
