using System.ComponentModel.DataAnnotations;

namespace TaskNest.API.Models;

public class TaskItem
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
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

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
