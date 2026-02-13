using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.Models;

namespace TaskFlow.Api.Repositories;

public class EfUserRepository(TaskFlowDbContext db) : IUserRepository
{
    public async Task<User> AddAsync(User user)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    public Task<List<User>> GetAllAsync()
        => db.Users.OrderByDescending(u => u.CreatedAt).ToListAsync();

    public Task<User?> GetByIdAsync(int id)
        => db.Users.FirstOrDefaultAsync(u => u.Id == id);

    public Task<User?> GetByEmailAsync(string email)
        => db.Users.FirstOrDefaultAsync(u => u.Email == email);
}
