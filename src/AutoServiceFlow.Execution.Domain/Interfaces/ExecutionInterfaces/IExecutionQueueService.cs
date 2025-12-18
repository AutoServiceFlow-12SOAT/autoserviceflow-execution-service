namespace AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;

public interface IExecutionQueueService
{
    Task EnqueueAsync(Guid executionId, int priority, CancellationToken ct = default);
    Task<Guid?> DequeueAsync(CancellationToken ct = default);
    Task<IEnumerable<Guid>> PeekAsync(int count = 10, CancellationToken ct = default);
    Task<int> GetQueueLengthAsync(CancellationToken ct = default);
    Task RemoveAsync(Guid executionId, CancellationToken ct = default);
    Task UpdatePriorityAsync(Guid executionId, int newPriority, CancellationToken ct = default);
}

