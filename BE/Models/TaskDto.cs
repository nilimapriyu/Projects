namespace BE.Models;

public class TaskDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty; // todo, in-progress, review, done
    public string Priority { get; set; } = string.Empty; // low, medium, high
    public string Category { get; set; } = string.Empty; // work, personal, design, dev
    public DateTime DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
