using AutoServiceFlow.Execution.Domain.Entities.TechnicianEntities;
using AutoServiceFlow.Execution.Domain.Enums;

namespace AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;

public interface ITechnicianRepository
{
    Task<Technician?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Technician>> GetAllAsync(bool activeOnly = true, CancellationToken ct = default);
    Task<IEnumerable<Technician>> GetByStatusAsync(TechnicianStatus status, CancellationToken ct = default);
    Task<IEnumerable<Technician>> GetAvailableAsync(CancellationToken ct = default);
    Task<(IEnumerable<Technician> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken ct = default);
    Task AddAsync(Technician technician, CancellationToken ct = default);
    void Update(Technician technician);
    void Delete(Technician technician);
}

