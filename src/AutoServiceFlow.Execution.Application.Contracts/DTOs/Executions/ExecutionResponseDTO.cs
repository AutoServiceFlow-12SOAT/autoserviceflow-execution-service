namespace AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;

public record ExecutionResponseDto(
    Guid Id,
    string Code,
    Guid OrderId,
    string OrderCode,
    Guid ClientId,
    string ClientName,
    Guid VehicleId,
    string VehicleDescription,
    Guid BudgetId,
    string BudgetCode,
    Guid? TechnicianId,
    string? TechnicianName,
    Guid? WorkstationId,
    string? WorkstationName,
    string Status,
    int Priority,
    int ProgressPercent,
    string DiagnosticNotes,
    string RepairNotes,
    string? FailureReason,
    DateTime CreatedAt,
    DateTime? AssignedAt,
    DateTime? StartedAt,
    DateTime? CompletedAt,
    DateTime? EstimatedCompletionAt
);

