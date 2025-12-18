using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Enums;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Repositories.ExecutionRepositories;

public class ExecutionRepository : IExecutionRepository
{
    private readonly AppDbContext _context;

    public ExecutionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceExecution?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Executions.FirstOrDefaultAsync(e => e.Id == id, ct);
    }

    public async Task<ServiceExecution?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        return await _context.Executions.FirstOrDefaultAsync(e => e.Code.Value == code, ct);
    }

    public async Task<ServiceExecution?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default)
    {
        return await _context.Executions.FirstOrDefaultAsync(e => e.OrderId == orderId, ct);
    }

    public async Task<IEnumerable<ServiceExecution>> GetByStatusAsync(ExecutionStatus status, CancellationToken ct = default)
    {
        return await _context.Executions.Where(e => e.Status == status).ToListAsync(ct);
    }

    public async Task<IEnumerable<ServiceExecution>> GetByTechnicianIdAsync(Guid technicianId, CancellationToken ct = default)
    {
        return await _context.Executions.Where(e => e.TechnicianId == technicianId).ToListAsync(ct);
    }

    public async Task<IEnumerable<ServiceExecution>> GetQueueAsync(int limit = 50, CancellationToken ct = default)
    {
        return await _context.Executions
            .Where(e => e.Status == ExecutionStatus.InQueue)
            .OrderBy(e => e.Priority)
            .ThenBy(e => e.CreatedAt)
            .Take(limit)
            .ToListAsync(ct);
    }

    public async Task<(IEnumerable<ServiceExecution> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, ExecutionStatus? status = null, CancellationToken ct = default)
    {
        var query = _context.Executions.AsQueryable();

        if (status.HasValue)
            query = query.Where(e => e.Status == status.Value);

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(e => e.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task AddAsync(ServiceExecution execution, CancellationToken ct = default)
    {
        await _context.Executions.AddAsync(execution, ct);
        await _context.SaveChangesAsync(ct);
    }

    public void Update(ServiceExecution execution)
    {
        _context.Executions.Update(execution);
    }

    public void Delete(ServiceExecution execution)
    {
        _context.Executions.Remove(execution);
    }
}

