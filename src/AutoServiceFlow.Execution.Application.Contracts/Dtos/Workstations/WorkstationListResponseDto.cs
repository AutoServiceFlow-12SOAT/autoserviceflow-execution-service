namespace AutoServiceFlow.Execution.Application.Contracts.Dtos.Workstations;

public record WorkstationListResponseDto(
    IEnumerable<WorkstationListItemDto> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages
);

