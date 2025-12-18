namespace AutoServiceFlow.Execution.Application.Contracts.DTOs.Workstations;

public record WorkstationListResponseDTO(
    IEnumerable<WorkstationListItemDTO> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages
);

