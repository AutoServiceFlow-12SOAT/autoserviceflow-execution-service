namespace AutoServiceFlow.Execution.Application.Contracts.DTOs.Queue;

public record QueueResponseDTO(
    IEnumerable<QueueItemDTO> Items,
    int TotalCount
);

