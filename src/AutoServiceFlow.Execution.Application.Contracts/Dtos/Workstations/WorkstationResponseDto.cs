namespace AutoServiceFlow.Execution.Application.Contracts.Dtos.Workstations;

public record WorkstationResponseDto(
    Guid Id,
    string Name,
    string Description,
    string Status,
    Guid? CurrentExecutionId,
    Guid? CurrentTechnicianId,
    bool IsActive,
    DateTime CreatedAt
);

