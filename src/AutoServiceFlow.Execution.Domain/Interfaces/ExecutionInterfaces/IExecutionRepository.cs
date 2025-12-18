using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Enums;

namespace AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;

public interface IExecutionRepository
{
    Task<ServiceExecution?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ServiceExecution?> GetByCodeAsync(string code, CancellationToken ct = default);
    Task<ServiceExecution?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default);
    Task<IEnumerable<ServiceExecution>> GetByStatusAsync(ExecutionStatus status, CancellationToken ct = default);
    Task<IEnumerable<ServiceExecution>> GetByTechnicianIdAsync(Guid technicianId, CancellationToken ct = default);
    Task<IEnumerable<ServiceExecution>> GetQueueAsync(int limit = 50, CancellationToken ct = default);
    Task<(IEnumerable<ServiceExecution> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, ExecutionStatus? status = null, CancellationToken ct = default);
    Task AddAsync(ServiceExecution execution, CancellationToken ct = default);
    void Update(ServiceExecution execution);
    void Delete(ServiceExecution execution);
}

