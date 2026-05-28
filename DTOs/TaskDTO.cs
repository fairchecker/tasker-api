using System.ComponentModel.DataAnnotations;

namespace TaskApi.DTOs;

public class CreateTaskDto
{
    [Required, MaxLength(100)]
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class TaskResponseDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
}