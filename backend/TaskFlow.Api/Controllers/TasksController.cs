using Microsoft.AspNetCore.Mvc;
using TaskFlow.Api.Dtos;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController(TaskService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TaskCreateDto dto)
    {
        var created = await service.CreateAsync(dto);
        return Created($"/api/tasks/{created.Id}", created);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? userId, [FromQuery] string? status)
        => Ok(await service.GetAllAsync(userId, status));

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus([FromRoute] int id, [FromBody] TaskStatusUpdateDto dto)
    {
        await service.UpdateStatusAsync(id, dto);
        return Ok(new { id, status = dto.NewStatus });
    }
}
