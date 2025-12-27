using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Technicians;
using AutoServiceFlow.Execution.Domain.Entities.TechnicianEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;

namespace AutoServiceFlow.Execution.Application.UseCases.Technicians.Queries.List;

public class ListTechniciansHandler : IQueryHandler<ListTechniciansQuery, TechnicianListResponseDto>
{
    private readonly ITechnicianRepository _technicianRepository;

    public ListTechniciansHandler(ITechnicianRepository technicianRepository)
    {
        _technicianRepository = technicianRepository;
    }

    public async Task<TechnicianListResponseDto> Handle(ListTechniciansQuery query, CancellationToken ct)
    {
        var (items, totalCount) = await _technicianRepository.GetPagedAsync(query.Page, query.PageSize, ct);

        var dtos = items.Select(MapToListItem).ToList();
        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        return new TechnicianListResponseDto(dtos, query.Page, query.PageSize, totalCount, totalPages);
    }

    private static TechnicianListItemDto MapToListItem(Technician t) => new(
        t.Id,
        t.Name.Value,
        t.Specialization,
        t.Status.ToString(),
        t.IsActive,
        t.LastActivityAt
    );
}

