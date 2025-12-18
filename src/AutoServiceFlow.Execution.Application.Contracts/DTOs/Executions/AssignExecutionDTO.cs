namespace AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;

public record AssignExecutionDTO(
    Guid TechnicianId,
    Guid WorkstationId
);

