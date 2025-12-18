namespace AutoServiceFlow.Execution.Application.Contracts.DTOs.Technicians;

public record TechnicianListItemDTO(
    Guid Id,
    string Name,
    string Specialization,
    string Status,
    bool IsActive,
    DateTime? LastActivityAt
);

