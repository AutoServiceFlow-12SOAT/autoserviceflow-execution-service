namespace AutoServiceFlow.Execution.Application.Contracts.Dtos.Technicians;

public record TechnicianResponseDto(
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

