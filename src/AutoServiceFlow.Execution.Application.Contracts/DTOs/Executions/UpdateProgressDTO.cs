namespace AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;

public record UpdateProgressDTO(
    int ProgressPercent,
    string? RepairNotes = null
);

