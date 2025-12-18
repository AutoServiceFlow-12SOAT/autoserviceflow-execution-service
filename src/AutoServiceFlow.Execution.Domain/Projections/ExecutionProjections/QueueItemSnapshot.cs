namespace AutoServiceFlow.Execution.Domain.Projections.ExecutionProjections;

public record QueueItemSnapshot(
    Guid ExecutionId,
    string ExecutionCode,
    string OrderCode,
    string ClientName,
    string VehicleDescription,
    int Priority,
    int Position,
    DateTime CreatedAt
);

