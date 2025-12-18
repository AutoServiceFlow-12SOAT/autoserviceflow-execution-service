namespace AutoServiceFlow.Execution.Application.Contracts.DTOs.Technicians;

public record TechnicianResponseDTO(
    Guid Id,
    string Name,
    string Specialization,
    string Status,
    Guid? CurrentExecutionId,
    Guid? CurrentWorkstationId,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? LastActivityAt
);

