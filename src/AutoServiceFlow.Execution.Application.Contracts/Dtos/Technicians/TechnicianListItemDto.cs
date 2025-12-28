namespace AutoServiceFlow.Execution.Application.Contracts.Dtos.Technicians;

public record TechnicianListItemDto(
    Guid Id,
    string Name,
    string Specialization,
    string Status,
    bool IsActive,
    DateTime? LastActivityAt
);

