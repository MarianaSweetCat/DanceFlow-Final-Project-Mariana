// Mariana Alejandra López Rodríguez 2026-0911

using DanceFlow.Business.Exceptions;
using DanceFlow.Data.Repositories;
using DanceFlow.Entities;

namespace DanceFlow.Business.Services;

public interface IInscriptionService
{
    Task<List<Inscription>> GetAllAsync();
    Task<Inscription> FindInscriptionAsync(int id);
    Task<List<Inscription>> GetByStudentAsync(int studentId);
    Task<List<Inscription>> GetByClassAsync(int classId);
    Task<Inscription> AddAsync(Inscription inscription);
    Task<Inscription> UpdateAsync(Inscription inscription);
    Task DeleteAsync(int id);
}

public class InscriptionService : IInscriptionService
{
    private readonly IInscriptionRepository _inscriptions;
    private readonly IStudentRepository _students;
    private readonly IDanceClassRepository _classes;

    public InscriptionService(
        IInscriptionRepository inscriptions,
        IStudentRepository students,
        IDanceClassRepository classes)
    {
        _inscriptions = inscriptions;
        _students = students;
        _classes = classes;
    }

    public async Task<List<Inscription>> GetAllAsync()
    {
        return await _inscriptions.GetAllWithDetailsAsync();
    }

    public async Task<Inscription> FindInscriptionAsync(int id)
    {
        var inscription = await _inscriptions.GetByIdWithDetailsAsync(id);

        if (inscription == null)
            throw new BusinessException("Inscription not found.");

        return inscription;
    }

    public async Task<List<Inscription>> GetByStudentAsync(int studentId)
    {
        if (await _students.GetByIdAsync(studentId) == null)
            throw new BusinessException("Student not found.");

        return await _inscriptions.GetByStudentAsync(studentId);
    }

    public async Task<List<Inscription>> GetByClassAsync(int classId)
    {
        if (await _classes.GetByIdAsync(classId) == null)
            throw new BusinessException("Dance class not found.");

        return await _inscriptions.GetByClassAsync(classId);
    }

    public async Task<Inscription> AddAsync(Inscription inscription)
    {
        await ValidateAsync(inscription, 0);

        var toSave = new Inscription
        {
            StudentId = inscription.StudentId,
            DanceClassId = inscription.DanceClassId,
            InscriptionDate = inscription.InscriptionDate.Date
        };

        await _inscriptions.AddAsync(toSave);
        return toSave;
    }

    public async Task<Inscription> UpdateAsync(Inscription inscription)
    {
        var existing = await _inscriptions.GetByIdAsync(inscription.Id);
        if (existing == null)
            throw new BusinessException("Inscription not found.");

        await ValidateAsync(inscription, inscription.Id);

        existing.StudentId = inscription.StudentId;
        existing.DanceClassId = inscription.DanceClassId;
        existing.InscriptionDate = inscription.InscriptionDate.Date;

        await _inscriptions.UpdateAsync(existing);
        return existing;
    }

    public async Task DeleteAsync(int id)
    {
        var inscription = await _inscriptions.GetByIdAsync(id);
        if (inscription == null)
            throw new BusinessException("Inscription not found.");

        await _inscriptions.DeleteAsync(inscription);
    }

    // Reglas: estudiante y clase existen, no duplicada, hay cupo
    private async Task ValidateAsync(Inscription inscription, int currentId)
    {
        if (await _students.GetByIdAsync(inscription.StudentId) == null)
            throw new BusinessException("Student not found.");

        var danceClass = await _classes.GetByIdAsync(inscription.DanceClassId);
        if (danceClass == null)
            throw new BusinessException("Dance class not found.");

        if (await _inscriptions.ExistsAsync(inscription.StudentId, inscription.DanceClassId, currentId))
            throw new BusinessException("This student is already registered in this class.");

        int registered = await _classes.CountInscriptionsAsync(inscription.DanceClassId);

        // Al modificar, si la inscripción ya estaba en esta clase, no cuenta contra el cupo
        if (currentId != 0)
        {
            var existing = await _inscriptions.GetByIdAsync(currentId);
            if (existing != null && existing.DanceClassId == inscription.DanceClassId)
                registered--;
        }

        if (registered >= danceClass.Capacity)
            throw new BusinessException("This dance class has reached its maximum capacity.");
    }
}