using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.Dtos;

public class TaskStatusUpdateDto
{
    [Required(ErrorMessage = "NewStatus is required.")]
    public string NewStatus { get; set; } = default!;
}
