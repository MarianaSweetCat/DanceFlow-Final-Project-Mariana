// Mariana Alejandra López Rodríguez 2026-0911

using DanceFlow.Business.Exceptions;
using DanceFlow.Data.Repositories;
using DanceFlow.Entities;

namespace DanceFlow.Business.Services;

public interface IStudentService
{
    Task<List<Student>> GetAllAsync();
    Task<Student> FindStudentAsync(int id);          // SOBRECARGA 1: por ID
    Task<List<Student>> FindStudentAsync(string name); // SOBRECARGA 2: por nombre
    Task<Student> AddAsync(Student student);
    Task<Student> UpdateAsync(Student student);
    Task DeleteAsync(int id);
}

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;

    public StudentService(IStudentRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Student>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    // SOBRECARGA 1: busca un estudiante por ID
    public async Task<Student> FindStudentAsync(int id)
    {
        var student = await _repository.GetByIdAsync(id);

        if (student == null)
            throw new BusinessException("Student not found.");

        return student;
    }

    // SOBRECARGA 2: busca estudiantes por nombre (mismo nombre de método, distinto parámetro)
    public async Task<List<Student>> FindStudentAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new BusinessException("The name cannot be empty.");

        return await _repository.SearchByNameAsync(name.Trim());
    }

    public async Task<Student> AddAsync(Student student)
    {
        Validate(student);

        if (await _repository.EmailExistsAsync(student.Email))
            throw new BusinessException("This email is already registered.");

        await _repository.AddAsync(student);
        return student;
    }

    public async Task<Student> UpdateAsync(Student student)
    {
        Validate(student);

        var existing = await _repository.GetByIdAsync(student.Id);
        if (existing == null)
            throw new BusinessException("Student not found.");

        if (await _repository.EmailExistsAsync(student.Email, student.Id))
            throw new BusinessException("This email is already registered.");

        existing.Name = student.Name.Trim();
        existing.Age = student.Age;
        existing.Phone = student.Phone;
        existing.Email = student.Email.Trim();

        await _repository.UpdateAsync(existing);
        return existing;
    }

    public async Task DeleteAsync(int id)
    {
        var student = await _repository.GetByIdAsync(id);
        if (student == null)
            throw new BusinessException("Student not found.");

        if (await _repository.HasInscriptionsAsync(id))
            throw new BusinessException("This student has active inscriptions and cannot be deleted.");

        await _repository.DeleteAsync(student);
    }

    // Reglas de validación (las mismas de tu versión de consola)
    private void Validate(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.Name))
            throw new BusinessException("The name cannot be empty.");

        if (student.Age < 3 || student.Age > 100)
            throw new BusinessException("Age must be between 3 and 100.");

        var digits = new string(student.Phone.Where(char.IsDigit).ToArray());
        if (digits.Length != 10)
            throw new BusinessException("The phone number must contain exactly 10 digits.");
        student.Phone = digits;

        var email = student.Email.Trim();
        bool validEmail = email.Contains('@')
                          && email.LastIndexOf('.') > email.IndexOf('@')
                          && email.LastIndexOf('.') < email.Length - 1
                          && !email.Contains(' ');
        if (!validEmail)
            throw new BusinessException("Enter a valid email address.");
    }
}