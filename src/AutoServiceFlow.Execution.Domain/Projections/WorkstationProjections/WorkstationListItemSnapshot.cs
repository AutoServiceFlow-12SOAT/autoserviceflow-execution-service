using AutoServiceFlow.Execution.Domain.Enums;

namespace AutoServiceFlow.Execution.Domain.Projections.WorkstationProjections;

public record WorkstationListItemSnapshot(
    Guid Id,
    string Name,
    string Description,
    WorkstationStatus Status,
    bool IsActive
);

