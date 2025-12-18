using AutoServiceFlow.Execution.Domain.Entities.WorkstationEntities;
using AutoServiceFlow.Execution.Domain.Enums;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Repositories.WorkstationRepositories;

public class WorkstationRepository : IWorkstationRepository
{
    private readonly AppDbContext _context;

    public WorkstationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Workstation?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Workstations.FirstOrDefaultAsync(w => w.Id == id, ct);
    }

    public async Task<IEnumerable<Workstation>> GetAllAsync(bool activeOnly = true, CancellationToken ct = default)
    {
        var query = _context.Workstations.AsQueryable();
        if (activeOnly)
            query = query.Where(w => w.IsActive);
        return await query.ToListAsync(ct);
    }

    public async Task<IEnumerable<Workstation>> GetByStatusAsync(WorkstationStatus status, CancellationToken ct = default)
    {
        return await _context.Workstations.Where(w => w.Status == status && w.IsActive).ToListAsync(ct);
    }

    public async Task<IEnumerable<Workstation>> GetAvailableAsync(CancellationToken ct = default)
    {
        return await _context.Workstations
            .Where(w => w.Status == WorkstationStatus.Available && w.IsActive)
            .ToListAsync(ct);
    }

    public async Task<(IEnumerable<Workstation> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, CancellationToken ct = default)
    {
        var query = _context.Workstations.Where(w => w.IsActive);
        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderBy(w => w.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task AddAsync(Workstation workstation, CancellationToken ct = default)
    {
        await _context.Workstations.AddAsync(workstation, ct);
    }

    public void Update(Workstation workstation)
    {
        _context.Workstations.Update(workstation);
    }

    public void Delete(Workstation workstation)
    {
        _context.Workstations.Remove(workstation);
    }
}

