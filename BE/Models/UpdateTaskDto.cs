using System.ComponentModel.DataAnnotations;

namespace BE.Models;

public class UpdateTaskDto
{
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 150 characters")]
    public string? Title { get; set; }

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    [RegularExpression("^(todo|defined|in-progress|review|testing|done)$", ErrorMessage = "Status must be todo, defined, in-progress, review, testing, or done")]
    public string? Status { get; set; }

    [RegularExpression("^(low|medium|high)$", ErrorMessage = "Priority must be low, medium, or high")]
    public string? Priority { get; set; }

    [RegularExpression("^(work|personal|design|dev)$", ErrorMessage = "Category must be work, personal, design, or dev")]
    public string? Category { get; set; }

    public DateTime? DueDate { get; set; }
}
