// Mariana Alejandra López Rodríguez 2026-0911

using DanceFlow.Entities;
using Microsoft.EntityFrameworkCore;

namespace DanceFlow.Data.Repositories;

public interface IDanceClassRepository : IRepository<DanceClass>
{
    Task<List<DanceClass>> SearchByNameAsync(string name);
    Task<List<DanceClass>> SearchByInstructorAsync(string instructor);
    Task<int> CountInscriptionsAsync(int classId);
    Task<Dictionary<int, int>> GetInscriptionCountsAsync();
}

public class DanceClassRepository : Repository<DanceClass>, IDanceClassRepository
{
    public DanceClassRepository(DanceFlowDbContext context) : base(context)
    {
    }

    public async Task<List<DanceClass>> SearchByNameAsync(string name)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(d => EF.Functions.Like(d.Name, "%" + name + "%"))
            .OrderBy(d => d.Id)
            .ToListAsync();
    }

    public async Task<List<DanceClass>> SearchByInstructorAsync(string instructor)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(d => EF.Functions.Like(d.Instructor, "%" + instructor + "%"))
            .OrderBy(d => d.Id)
            .ToListAsync();
    }

    public async Task<int> CountInscriptionsAsync(int classId)
    {
        return await _context.Inscriptions.CountAsync(i => i.DanceClassId == classId);
    }

    // OPTIMIZACIÓN: una sola consulta agrupada en vez de una por clase (evita el problema N+1)
    public async Task<Dictionary<int, int>> GetInscriptionCountsAsync()
    {
        return await _context.Inscriptions
            .GroupBy(i => i.DanceClassId)
            .Select(g => new { ClassId = g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.ClassId, x => x.Total);
    }
}