namespace AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;

public record ExecutionListResponseDTO(
    IEnumerable<ExecutionListItemDTO> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages
);

