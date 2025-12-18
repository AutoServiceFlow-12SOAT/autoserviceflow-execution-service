using AutoServiceFlow.Execution.Domain.Enums;

namespace AutoServiceFlow.Execution.Domain.Projections.ExecutionProjections;

public record ExecutionListItemSnapshot(
    Guid Id,
    string Code,
    string OrderCode,
    string ClientName,
    string VehicleDescription,
    string? TechnicianName,
    string? WorkstationName,
    ExecutionStatus Status,
    int Priority,
    int ProgressPercent,
    DateTime CreatedAt,
    DateTime? EstimatedCompletionAt
);

