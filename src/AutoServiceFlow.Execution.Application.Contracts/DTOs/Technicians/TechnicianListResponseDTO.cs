namespace AutoServiceFlow.Execution.Application.Contracts.DTOs.Technicians;

public record TechnicianListResponseDTO(
    IEnumerable<TechnicianListItemDTO> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages
);

