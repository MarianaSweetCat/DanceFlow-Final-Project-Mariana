// Mariana Alejandra López Rodríguez 2026-0911

using DanceFlow.Entities;
using Microsoft.EntityFrameworkCore;

namespace DanceFlow.Data.Repositories;

public interface IInscriptionRepository : IRepository<Inscription>
{
    Task<Inscription?> GetByIdWithDetailsAsync(int id);
    Task<List<Inscription>> GetAllWithDetailsAsync();
    Task<List<Inscription>> GetByStudentAsync(int studentId);
    Task<List<Inscription>> GetByClassAsync(int classId);
    Task<bool> ExistsAsync(int studentId, int classId, int currentId = 0);
}

public class InscriptionRepository : Repository<Inscription>, IInscriptionRepository
{
    public InscriptionRepository(DanceFlowDbContext context) : base(context)
    {
    }

    public async Task<Inscription?> GetByIdWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(i => i.Student)
            .Include(i => i.DanceClass)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<List<Inscription>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Include(i => i.Student)
            .Include(i => i.DanceClass)
            .OrderBy(i => i.Id)
            .ToListAsync();
    }

    public async Task<List<Inscription>> GetByStudentAsync(int studentId)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(i => i.Student)
            .Include(i => i.DanceClass)
            .Where(i => i.StudentId == studentId)
            .OrderBy(i => i.Id)
            .ToListAsync();
    }

    public async Task<List<Inscription>> GetByClassAsync(int classId)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(i => i.Student)
            .Include(i => i.DanceClass)
            .Where(i => i.DanceClassId == classId)
            .OrderBy(i => i.Id)
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(int studentId, int classId, int currentId = 0)
    {
        return await _dbSet.AnyAsync(i => i.StudentId == studentId
                                          && i.DanceClassId == classId
                                          && i.Id != currentId);
    }
}