namespace AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;

public record AssignExecutionDto(
    Guid TechnicianId,
    Guid WorkstationId
);

