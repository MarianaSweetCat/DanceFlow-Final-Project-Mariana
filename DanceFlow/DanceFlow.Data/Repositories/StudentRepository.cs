// Mariana Alejandra López Rodríguez 2026-0911

using DanceFlow.Entities;
using Microsoft.EntityFrameworkCore;

namespace DanceFlow.Data.Repositories;

public interface IStudentRepository : IRepository<Student>
{
    Task<List<Student>> SearchByNameAsync(string name);
    Task<bool> EmailExistsAsync(string email, int currentStudentId = 0);
    Task<bool> HasInscriptionsAsync(int studentId);
}

public class StudentRepository : Repository<Student>, IStudentRepository
{
    public StudentRepository(DanceFlowDbContext context) : base(context)
    {
    }

    public async Task<List<Student>> SearchByNameAsync(string name)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(s => EF.Functions.Like(s.Name, "%" + name + "%"))
            .OrderBy(s => s.Id)
            .ToListAsync();
    }

    public async Task<bool> EmailExistsAsync(string email, int currentStudentId = 0)
    {
        return await _dbSet.AnyAsync(s => s.Email.ToLower() == email.ToLower()
                                          && s.Id != currentStudentId);
    }

    public async Task<bool> HasInscriptionsAsync(int studentId)
    {
        return await _context.Inscriptions.AnyAsync(i => i.StudentId == studentId);
    }
}