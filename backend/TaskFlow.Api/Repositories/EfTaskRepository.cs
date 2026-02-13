using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.Models;
using DomainTaskStatus = TaskFlow.Api.Models.TaskStatus;

namespace TaskFlow.Api.Repositories;

public class EfTaskRepository(TaskFlowDbContext db) : ITaskRepository
{
    public async Task<TaskItem> AddAsync(TaskItem task)
    {
        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        return task;
    }

    public Task<TaskItem?> GetByIdAsync(int id)
        => db.Tasks.FirstOrDefaultAsync(t => t.Id == id);

    public async Task<List<TaskItem>> GetAllAsync(int? userId, DomainTaskStatus? status)
    {
        var q = db.Tasks.AsQueryable();

        if (userId.HasValue)
            q = q.Where(t => t.AssignedUserId == userId.Value);

        if (status.HasValue)
            q = q.Where(t => t.Status == status.Value);

        return await q.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }

    public async Task UpdateAsync(TaskItem task)
    {
        db.Tasks.Update(task);
        await db.SaveChangesAsync();
    }
}
