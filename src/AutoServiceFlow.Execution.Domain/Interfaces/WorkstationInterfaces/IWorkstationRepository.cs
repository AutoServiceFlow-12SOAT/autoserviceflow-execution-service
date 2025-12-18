using AutoServiceFlow.Execution.Domain.Entities.WorkstationEntities;
using AutoServiceFlow.Execution.Domain.Enums;

namespace AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;

public interface IWorkstationRepository
{
    Task<Workstation?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Workstation>> GetAllAsync(bool activeOnly = true, CancellationToken ct = default);
    Task<IEnumerable<Workstation>> GetByStatusAsync(WorkstationStatus status, CancellationToken ct = default);
    Task<IEnumerable<Workstation>> GetAvailableAsync(CancellationToken ct = default);
    Task<(IEnumerable<Workstation> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken ct = default);
    Task AddAsync(Workstation workstation, CancellationToken ct = default);
    void Update(Workstation workstation);
    void Delete(Workstation workstation);
}

