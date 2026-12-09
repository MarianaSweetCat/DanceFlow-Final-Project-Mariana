// Mariana Alejandra López Rodríguez 2026-0911

using DanceFlow.Business.Services;
using DanceFlow.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DanceFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController(IStudentService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Student>>> GetAll() => await service.GetAllAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Student>> GetById(int id) => await service.FindStudentAsync(id);

    [HttpGet("search")]
    public async Task<ActionResult<List<Student>>> Search([FromQuery] string name) =>
        await service.FindStudentAsync(name);

    [HttpPost]
    public async Task<ActionResult<Student>> Create(Student student) =>
        await service.AddAsync(student);

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Student>> Update(int id, Student student)
    {
        student.Id = id;
        return await service.UpdateAsync(student);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}