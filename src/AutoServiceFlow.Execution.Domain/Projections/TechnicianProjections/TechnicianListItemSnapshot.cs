using AutoServiceFlow.Execution.Domain.Enums;

namespace AutoServiceFlow.Execution.Domain.Projections.TechnicianProjections;

public record TechnicianListItemSnapshot(
    Guid Id,
    string Name,
    string Specialization,
    TechnicianStatus Status,
    bool IsActive,
    DateTime? LastActivityAt
);

