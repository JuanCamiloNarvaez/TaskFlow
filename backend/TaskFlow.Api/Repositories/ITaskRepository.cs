using TaskFlow.Api.Models;

namespace TaskFlow.Api.Repositories;

public interface ITaskRepository
{
    Task<TaskItem> AddAsync(TaskItem task);
    Task<List<TaskItem>> GetAllAsync(int? userId, Models.TaskStatus? status);
    Task<TaskItem?> GetByIdAsync(int id);
    Task UpdateAsync(TaskItem task);
}
