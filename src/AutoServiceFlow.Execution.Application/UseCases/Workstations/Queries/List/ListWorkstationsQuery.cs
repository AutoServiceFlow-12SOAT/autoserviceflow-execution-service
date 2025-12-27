using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Workstations;

namespace AutoServiceFlow.Execution.Application.UseCases.Workstations.Queries.List;

public record ListWorkstationsQuery(int Page, int PageSize) : IQuery<WorkstationListResponseDto>;

