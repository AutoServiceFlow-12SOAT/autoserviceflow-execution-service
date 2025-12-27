using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Workstations;
using AutoServiceFlow.Execution.Domain.Entities.WorkstationEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;

namespace AutoServiceFlow.Execution.Application.UseCases.Workstations.Queries.List;

public class ListWorkstationsHandler : IQueryHandler<ListWorkstationsQuery, WorkstationListResponseDto>
{
    private readonly IWorkstationRepository _workstationRepository;

    public ListWorkstationsHandler(IWorkstationRepository workstationRepository)
    {
        _workstationRepository = workstationRepository;
    }

    public async Task<WorkstationListResponseDto> Handle(ListWorkstationsQuery query, CancellationToken ct)
    {
        var (items, totalCount) = await _workstationRepository.GetPagedAsync(query.Page, query.PageSize, ct);

        var dtos = items.Select(MapToListItem).ToList();
        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        return new WorkstationListResponseDto(dtos, query.Page, query.PageSize, totalCount, totalPages);
    }

    private static WorkstationListItemDto MapToListItem(Workstation w) => new(
        w.Id,
        w.Name.Value,
        w.Description,
        w.Status.ToString(),
        w.IsActive
    );
}

