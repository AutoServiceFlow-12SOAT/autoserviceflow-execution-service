using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Queries.List;

public class ListExecutionsHandler : IQueryHandler<ListExecutionsQuery, ExecutionListResponseDTO>
{
    private readonly IExecutionRepository _executionRepository;

    public ListExecutionsHandler(IExecutionRepository executionRepository)
    {
        _executionRepository = executionRepository;
    }

    public async Task<ExecutionListResponseDTO> Handle(ListExecutionsQuery query, CancellationToken ct)
    {
        var (items, totalCount) = await _executionRepository.GetPagedAsync(query.Page, query.PageSize, query.Status, ct);

        var dtos = items.Select(MapToListItem).ToList();
        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        return new ExecutionListResponseDTO(dtos, query.Page, query.PageSize, totalCount, totalPages);
    }

    private static ExecutionListItemDTO MapToListItem(ServiceExecution e) => new(
        e.Id,
        e.Code.Value,
        e.OrderCode,
        e.ClientName,
        e.VehicleDescription,
        e.TechnicianName,
        e.WorkstationName,
        e.Status.ToString(),
        e.Priority,
        e.ProgressPercent,
        e.CreatedAt,
        e.EstimatedCompletionAt
    );
}

