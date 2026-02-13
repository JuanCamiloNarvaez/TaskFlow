using Microsoft.AspNetCore.Mvc;
using TaskFlow.Api.Dtos;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(UserService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UserCreateDto dto)
    {
        var created = await service.CreateAsync(dto);
        return Created($"/api/users/{created.Id}", created);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await service.GetAllAsync());
}
