using AutoServiceFlow.Execution.Domain.Entities.TechnicianEntities;
using AutoServiceFlow.Execution.Domain.Enums;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Repositories.TechnicianRepositories;

public class TechnicianRepository : ITechnicianRepository
{
    private readonly AppDbContext _context;

    public TechnicianRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Technician?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Technicians.FirstOrDefaultAsync(t => t.Id == id, ct);
    }

    public async Task<IEnumerable<Technician>> GetAllAsync(bool activeOnly = true, CancellationToken ct = default)
    {
        var query = _context.Technicians.AsQueryable();
        if (activeOnly)
            query = query.Where(t => t.IsActive);
        return await query.ToListAsync(ct);
    }

    public async Task<IEnumerable<Technician>> GetByStatusAsync(TechnicianStatus status, CancellationToken ct = default)
    {
        return await _context.Technicians.Where(t => t.Status == status && t.IsActive).ToListAsync(ct);
    }

    public async Task<IEnumerable<Technician>> GetAvailableAsync(CancellationToken ct = default)
    {
        return await _context.Technicians
            .Where(t => t.Status == TechnicianStatus.Available && t.IsActive)
            .ToListAsync(ct);
    }

    public async Task<(IEnumerable<Technician> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, CancellationToken ct = default)
    {
        var query = _context.Technicians.Where(t => t.IsActive);
        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderBy(t => t.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task AddAsync(Technician technician, CancellationToken ct = default)
    {
        await _context.Technicians.AddAsync(technician, ct);
    }

    public void Update(Technician technician)
    {
        _context.Technicians.Update(technician);
    }

    public void Delete(Technician technician)
    {
        _context.Technicians.Remove(technician);
    }
}

