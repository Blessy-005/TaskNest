using System.ComponentModel.DataAnnotations;

namespace TaskNest.API.DTOs;

public class CreateTaskDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(Low|Medium|High)$")]
    public string Priority { get; set; } = "Medium";

    [Required]
    [RegularExpression("^(Pending|InProgress|Completed)$")]
    public string Status { get; set; } = "Pending";

    public DateTime DueDate { get; set; }
}
