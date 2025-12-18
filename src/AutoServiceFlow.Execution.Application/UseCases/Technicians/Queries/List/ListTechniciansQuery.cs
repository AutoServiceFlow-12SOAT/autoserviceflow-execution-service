using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Technicians;

namespace AutoServiceFlow.Execution.Application.UseCases.Technicians.Queries.List;

public record ListTechniciansQuery(int Page, int PageSize) : IQuery<TechnicianListResponseDTO>;

