namespace AutoServiceFlow.Execution.Application.Contracts.DTOs.Workstations;

public record WorkstationResponseDTO(
    Guid Id,
    string Name,
    string Description,
    string Status,
    Guid? CurrentExecutionId,
    Guid? CurrentTechnicianId,
    bool IsActive,
    DateTime CreatedAt
);

