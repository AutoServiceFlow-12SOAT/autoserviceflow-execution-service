namespace AutoServiceFlow.Execution.Application.Contracts.Dtos.Workstations;

public record WorkstationListItemDto(
    Guid Id,
    string Name,
    string Description,
    string Status,
    bool IsActive
);

