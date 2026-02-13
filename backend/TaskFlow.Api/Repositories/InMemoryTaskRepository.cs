using TaskFlow.Api.Models;

namespace TaskFlow.Api.Repositories;

public class InMemoryTaskRepository : ITaskRepository
{
    private static int _id = 0;
    private static readonly List<TaskItem> _tasks = new();

    public Task<TaskItem> AddAsync(TaskItem task)
    {
        task.Id = Interlocked.Increment(ref _id);
        task.CreatedAt = DateTime.UtcNow;
        _tasks.Add(task);
        return Task.FromResult(task);
    }

    public Task<List<TaskItem>> GetAllAsync(int? userId, Models.TaskStatus? status)
    {
        var q = _tasks.AsQueryable();

        if (userId.HasValue)
            q = q.Where(t => t.AssignedUserId == userId.Value);

        if (status.HasValue)
            q = q.Where(t => t.Status == status.Value);

        return Task.FromResult(q.OrderByDescending(t => t.CreatedAt).ToList());
    }

    public Task<TaskItem?> GetByIdAsync(int id)
        => Task.FromResult(_tasks.FirstOrDefault(t => t.Id == id));

    public Task UpdateAsync(TaskItem task) => Task.CompletedTask;
}
