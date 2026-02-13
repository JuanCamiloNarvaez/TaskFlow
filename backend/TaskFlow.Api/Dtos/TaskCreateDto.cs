using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.Dtos;

public class TaskCreateDto
{
    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(200, ErrorMessage = "Title must be at most 200 characters.")]
    public string Title { get; set; } = default!;

    [MaxLength(1000, ErrorMessage = "Description must be at most 1000 characters.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "AssignedUserId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "AssignedUserId must be a positive number.")]
    public int AssignedUserId { get; set; }

    // JSON como string (validaremos en service)
    public string? AdditionalDataJson { get; set; }
}
