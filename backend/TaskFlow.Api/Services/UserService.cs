using TaskFlow.Api.Common;
using TaskFlow.Api.Dtos;
using TaskFlow.Api.Models;
using TaskFlow.Api.Repositories;

namespace TaskFlow.Api.Services;

public class UserService(IUserRepository repo)
{
    public async Task<UserReadDto> CreateAsync(UserCreateDto dto)
    {
        var email = dto.Email.Trim();
        var name = dto.Name.Trim();

        var existing = await repo.GetByEmailAsync(email);
        if (existing is not null)
            throw new ApiException(409, "Email already exists.");

        var user = await repo.AddAsync(new User { Name = name, Email = email });

        return new UserReadDto(user.Id, user.Name, user.Email, user.CreatedAt);
    }

    public async Task<List<UserReadDto>> GetAllAsync()
        => (await repo.GetAllAsync())
            .Select(u => new UserReadDto(u.Id, u.Name, u.Email, u.CreatedAt))
            .ToList();
}
