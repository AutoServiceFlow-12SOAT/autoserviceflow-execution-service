namespace AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;

public record UpdateProgressDto(
    int ProgressPercent,
    string? RepairNotes = null
);

