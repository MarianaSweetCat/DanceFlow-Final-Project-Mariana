// Mariana Alejandra López Rodríguez 2026-0911

using DanceFlow.Business.Services;
using DanceFlow.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DanceFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InscriptionsController(IInscriptionService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Inscription>>> GetAll() => await service.GetAllAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Inscription>> GetById(int id) => await service.FindInscriptionAsync(id);

    [HttpGet("student/{studentId:int}")]
    public async Task<ActionResult<List<Inscription>>> GetByStudent(int studentId) =>
        await service.GetByStudentAsync(studentId);

    [HttpGet("class/{classId:int}")]
    public async Task<ActionResult<List<Inscription>>> GetByClass(int classId) =>
        await service.GetByClassAsync(classId);

    [HttpPost]
    public async Task<ActionResult<Inscription>> Create(Inscription inscription) =>
        await service.AddAsync(inscription);

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Inscription>> Update(int id, Inscription inscription)
    {
        inscription.Id = id;
        return await service.UpdateAsync(inscription);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}