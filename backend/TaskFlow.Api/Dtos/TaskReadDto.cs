namespace TaskFlow.Api.Dtos;

public record TaskReadDto(
    int Id,
    string Title,
    string? Description,
    string Status,
    int AssignedUserId,
    string AssignedUserName,
    DateTime CreatedAt,
    string? AdditionalDataJson
);
