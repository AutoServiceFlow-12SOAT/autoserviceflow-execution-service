namespace AutoServiceFlow.Execution.Application.Contracts.DTOs.Workstations;

public record WorkstationListItemDTO(
    Guid Id,
    string Name,
    string Description,
    string Status,
    bool IsActive
);

