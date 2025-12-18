namespace AutoServiceFlow.Execution.Application.Contracts.DTOs.Queue;

public record QueueItemDTO(
    Guid ExecutionId,
    string ExecutionCode,
    string OrderCode,
    string ClientName,
    string VehicleDescription,
    int Priority,
    int Position,
    DateTime CreatedAt
);

