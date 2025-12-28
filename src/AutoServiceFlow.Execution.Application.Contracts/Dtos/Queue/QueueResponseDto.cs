namespace AutoServiceFlow.Execution.Application.Contracts.Dtos.Queue;

public record QueueResponseDto(
    IEnumerable<QueueItemDto> Items,
    int TotalCount
);

