using TaskFlow.Api.Models;

namespace TaskFlow.Api.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    private static int _id = 0;
    private static readonly List<User> _users = new();

    public Task<User> AddAsync(User user)
    {
        user.Id = Interlocked.Increment(ref _id);
        user.CreatedAt = DateTime.UtcNow;
        _users.Add(user);
        return Task.FromResult(user);
    }

    public Task<List<User>> GetAllAsync()
        => Task.FromResult(_users.ToList());

    public Task<User?> GetByIdAsync(int id)
        => Task.FromResult(_users.FirstOrDefault(u => u.Id == id));

    public Task<User?> GetByEmailAsync(string email)
        => Task.FromResult(_users.FirstOrDefault(u =>
            u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)));
}
