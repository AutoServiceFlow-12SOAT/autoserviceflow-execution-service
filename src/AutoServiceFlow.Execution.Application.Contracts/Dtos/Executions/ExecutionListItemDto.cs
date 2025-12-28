namespace AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;

public record ExecutionListItemDto(
    Guid Id,
    string Code,
    string OrderCode,
    string ClientName,
    string VehicleDescription,
    string? TechnicianName,
    string? WorkstationName,
    string Status,
    int Priority,
    int ProgressPercent,
    DateTime CreatedAt,
    DateTime? EstimatedCompletionAt
);

