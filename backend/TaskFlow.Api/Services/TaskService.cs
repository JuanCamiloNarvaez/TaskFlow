using System.Text.Json;
using TaskFlow.Api.Common;
using TaskFlow.Api.Dtos;
using TaskFlow.Api.Models;
using TaskFlow.Api.Repositories;

namespace TaskFlow.Api.Services;

public class TaskService(ITaskRepository taskRepo, IUserRepository userRepo)
{
    public async Task<TaskReadDto> CreateAsync(TaskCreateDto dto)
    {
        // Required del Title/UserId lo hace el ModelState, pero limpiamos strings igualmente
        var title = dto.Title.Trim();
        var description = dto.Description?.Trim();

        // Regla: debe existir usuario asignado
        var user = await userRepo.GetByIdAsync(dto.AssignedUserId);
        if (user is null)
            throw new ApiException(400, "AssignedUserId must reference an existing user.");

        // Validación JSON (en DB también estará con ISJSON, pero aquí fallamos rápido)
        if (!string.IsNullOrWhiteSpace(dto.AdditionalDataJson))
        {
            try { JsonDocument.Parse(dto.AdditionalDataJson); }
            catch { throw new ApiException(400, "AdditionalDataJson must be valid JSON."); }
        }

        var task = new TaskItem
        {
            Title = title,
            Description = description,
            AssignedUserId = user.Id,
            Status = Models.TaskStatus.Pending,
            AdditionalDataJson = dto.AdditionalDataJson
        };

        var created = await taskRepo.AddAsync(task);

        return new TaskReadDto(
            created.Id,
            created.Title,
            created.Description,
            created.Status.ToString(),
            created.AssignedUserId,
            user.Name,
            created.CreatedAt,
            created.AdditionalDataJson
        );
    }

    public async Task<List<TaskReadDto>> GetAllAsync(int? userId, string? status)
    {
        Models.TaskStatus? parsedStatus = null;

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<Models.TaskStatus>(status, true, out var st))
                throw new ApiException(400, "Invalid status. Allowed: Pending, InProgress, Done.");
            parsedStatus = st;
        }

        var tasks = await taskRepo.GetAllAsync(userId, parsedStatus);

        // Resolución de nombres (in-memory)
        var users = await userRepo.GetAllAsync();
        var userMap = users.ToDictionary(u => u.Id, u => u.Name);

        return tasks.Select(t => new TaskReadDto(
            t.Id,
            t.Title,
            t.Description,
            t.Status.ToString(),
            t.AssignedUserId,
            userMap.TryGetValue(t.AssignedUserId, out var name) ? name : "Unknown",
            t.CreatedAt,
            t.AdditionalDataJson
        )).ToList();
    }

    public async Task UpdateStatusAsync(int id, TaskStatusUpdateDto dto)
    {
        if (!Enum.TryParse<Models.TaskStatus>(dto.NewStatus, true, out var newStatus))
            throw new ApiException(400, "Invalid status. Allowed: Pending, InProgress, Done.");

        var task = await taskRepo.GetByIdAsync(id);
        if (task is null)
            throw new ApiException(404, "Task not found.");

        // Regla: No Pending -> Done directo
        if (task.Status == Models.TaskStatus.Pending && newStatus == Models.TaskStatus.Done)
            throw new ApiException(400, "Cannot change status directly from Pending to Done.");

        task.Status = newStatus;
        await taskRepo.UpdateAsync(task);
    }
}
