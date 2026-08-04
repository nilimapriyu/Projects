using System.ComponentModel.DataAnnotations;

namespace BE.Models;

public class CreateTaskDto
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 150 characters")]
    public string Title { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Status is required")]
    [RegularExpression("^(todo|defined|in-progress|review|testing|done)$", ErrorMessage = "Status must be todo, defined, in-progress, review, testing, or done")]
    public string Status { get; set; } = "todo";

    [Required(ErrorMessage = "Priority is required")]
    [RegularExpression("^(low|medium|high)$", ErrorMessage = "Priority must be low, medium, or high")]
    public string Priority { get; set; } = "medium";

    [Required(ErrorMessage = "Category is required")]
    [RegularExpression("^(work|personal|design|dev)$", ErrorMessage = "Category must be work, personal, design, or dev")]
    public string Category { get; set; } = "work";

    [Required(ErrorMessage = "Due date is required")]
    public DateTime DueDate { get; set; }
}
