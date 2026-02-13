namespace TaskFlow.Api.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public TaskStatus Status { get; set; } = TaskStatus.Pending;

    public int AssignedUserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // En DB será NVARCHAR(MAX)
    public string? AdditionalDataJson { get; set; }
}
