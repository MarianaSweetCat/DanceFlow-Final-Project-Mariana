// Mariana Alejandra López Rodríguez 2026-0911

using DanceFlow.Business.Services;
using DanceFlow.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DanceFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DanceClassesController(IDanceClassService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<DanceClassInfo>>> GetAll() => await service.GetAllAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DanceClass>> GetById(int id) => await service.FindClassAsync(id);

    [HttpGet("search")]
    public async Task<ActionResult<List<DanceClass>>> Search([FromQuery] string text, [FromQuery] bool byInstructor = false) =>
        await service.FindClassAsync(text, byInstructor);

    [HttpPost]
    public async Task<ActionResult<DanceClass>> Create(DanceClass danceClass) =>
        await service.AddAsync(danceClass);

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DanceClass>> Update(int id, DanceClass danceClass)
    {
        danceClass.Id = id;
        return await service.UpdateAsync(danceClass);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}