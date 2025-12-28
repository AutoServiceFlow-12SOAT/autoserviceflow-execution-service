namespace AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;

public record ExecutionListResponseDto(
    IEnumerable<ExecutionListItemDto> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages
);

