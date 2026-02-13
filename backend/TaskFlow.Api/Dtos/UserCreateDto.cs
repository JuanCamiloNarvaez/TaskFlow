using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.Dtos;

public class UserCreateDto
{
    [Required(ErrorMessage = "Name is required.")]
    [MaxLength(120, ErrorMessage = "Name must be at most 120 characters.")]
    public string Name { get; set; } = default!;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Email is not valid.")]
    [MaxLength(255, ErrorMessage = "Email must be at most 255 characters.")]
    public string Email { get; set; } = default!;
}
