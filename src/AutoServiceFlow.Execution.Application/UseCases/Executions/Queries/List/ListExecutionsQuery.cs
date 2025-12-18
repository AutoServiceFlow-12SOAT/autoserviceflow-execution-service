using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;
using AutoServiceFlow.Execution.Domain.Enums;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Queries.List;

public record ListExecutionsQuery(int Page, int PageSize, ExecutionStatus? Status = null) : IQuery<ExecutionListResponseDTO>;

