using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Queue;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;

namespace AutoServiceFlow.Execution.Application.UseCases.Queue.Queries.GetQueue;

public class GetQueueHandler : IQueryHandler<GetQueueQuery, QueueResponseDTO>
{
    private readonly IExecutionRepository _executionRepository;
    private readonly IExecutionQueueService _queueService;

    public GetQueueHandler(IExecutionRepository executionRepository, IExecutionQueueService queueService)
    {
        _executionRepository = executionRepository;
        _queueService = queueService;
    }

    public async Task<QueueResponseDTO> Handle(GetQueueQuery query, CancellationToken ct)
    {
        var queuedIds = await _queueService.PeekAsync(query.Limit, ct);
        var totalCount = await _queueService.GetQueueLengthAsync(ct);

        var items = new List<QueueItemDTO>();
        var position = 1;

        foreach (var id in queuedIds)
        {
            var execution = await _executionRepository.GetByIdAsync(id, ct);
            if (execution != null)
            {
                items.Add(new QueueItemDTO(
                    execution.Id,
                    execution.Code.Value,
                    execution.OrderCode,
                    execution.ClientName,
                    execution.VehicleDescription,
                    execution.Priority,
                    position++,
                    execution.CreatedAt
                ));
            }
        }

        return new QueueResponseDTO(items, totalCount);
    }
}

