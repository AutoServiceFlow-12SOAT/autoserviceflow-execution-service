namespace AutoServiceFlow.Execution.Application.Contracts.Dtos.Technicians;

public record TechnicianListResponseDto(
    IEnumerable<TechnicianListItemDto> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages
);

