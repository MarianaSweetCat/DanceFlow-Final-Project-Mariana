// Mariana Alejandra López Rodríguez 2026-0911

using DanceFlow.Business.Exceptions;
using DanceFlow.Data.Repositories;
using DanceFlow.Entities;

namespace DanceFlow.Business.Services;

// DTO para mostrar la clase junto con su cantidad de inscritos
public class DanceClassInfo
{
    public DanceClass DanceClass { get; set; } = null!;
    public int RegisteredStudents { get; set; }
}

public interface IDanceClassService
{
    Task<List<DanceClassInfo>> GetAllAsync();
    Task<DanceClass> FindClassAsync(int id);              // SOBRECARGA 1
    Task<List<DanceClass>> FindClassAsync(string text, bool byInstructor); // SOBRECARGA 2
    Task<DanceClass> AddAsync(DanceClass danceClass);
    Task<DanceClass> UpdateAsync(DanceClass danceClass);
    Task DeleteAsync(int id);
}

public class DanceClassService : IDanceClassService
{
    private readonly IDanceClassRepository _repository;

    public DanceClassService(IDanceClassRepository repository)
    {
        _repository = repository;
    }

    // OPTIMIZACIÓN: 2 consultas en total, sin importar cuántas clases haya
    public async Task<List<DanceClassInfo>> GetAllAsync()
    {
        var classes = await _repository.GetAllAsync();
        var counts = await _repository.GetInscriptionCountsAsync();

        return classes
            .OrderBy(c => c.Id)
            .Select(c => new DanceClassInfo
            {
                DanceClass = c,
                RegisteredStudents = counts.GetValueOrDefault(c.Id, 0)
            })
            .ToList();
    }

    public async Task<DanceClass> FindClassAsync(int id)
    {
        var danceClass = await _repository.GetByIdAsync(id);

        if (danceClass == null)
            throw new BusinessException("Dance class not found.");

        return danceClass;
    }

    // SOBRECARGA 2: busca por nombre o por instructor
    public async Task<List<DanceClass>> FindClassAsync(string text, bool byInstructor)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new BusinessException("The search text cannot be empty.");

        return byInstructor
            ? await _repository.SearchByInstructorAsync(text.Trim())
            : await _repository.SearchByNameAsync(text.Trim());
    }

    public async Task<DanceClass> AddAsync(DanceClass danceClass)
    {
        Validate(danceClass);

        await _repository.AddAsync(danceClass);
        return danceClass;
    }

    public async Task<DanceClass> UpdateAsync(DanceClass danceClass)
    {
        Validate(danceClass);

        var existing = await _repository.GetByIdAsync(danceClass.Id);
        if (existing == null)
            throw new BusinessException("Dance class not found.");

        int current = await _repository.CountInscriptionsAsync(danceClass.Id);
        if (danceClass.Capacity < current)
            throw new BusinessException($"Capacity cannot be lower than the current inscriptions ({current}).");

        existing.Name = danceClass.Name.Trim();
        existing.Instructor = danceClass.Instructor.Trim();
        existing.Schedule = danceClass.Schedule.Trim();
        existing.Capacity = danceClass.Capacity;

        await _repository.UpdateAsync(existing);
        return existing;
    }

    public async Task DeleteAsync(int id)
    {
        var danceClass = await _repository.GetByIdAsync(id);
        if (danceClass == null)
            throw new BusinessException("Dance class not found.");

        if (await _repository.CountInscriptionsAsync(id) > 0)
            throw new BusinessException("This class has active inscriptions and cannot be deleted.");

        await _repository.DeleteAsync(danceClass);
    }

    private static void Validate(DanceClass danceClass)
    {
        if (string.IsNullOrWhiteSpace(danceClass.Name))
            throw new BusinessException("The class name cannot be empty.");

        if (string.IsNullOrWhiteSpace(danceClass.Instructor))
            throw new BusinessException("The instructor cannot be empty.");

        if (string.IsNullOrWhiteSpace(danceClass.Schedule))
            throw new BusinessException("The schedule cannot be empty.");

        if (danceClass.Capacity < 1)
            throw new BusinessException("Capacity must be at least 1.");
    }
}