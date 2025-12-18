using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Workstations;

namespace AutoServiceFlow.Execution.Application.UseCases.Workstations.Queries.List;

public record ListWorkstationsQuery(int Page, int PageSize) : IQuery<WorkstationListResponseDTO>;

