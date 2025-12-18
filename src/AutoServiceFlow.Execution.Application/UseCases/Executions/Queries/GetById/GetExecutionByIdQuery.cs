using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Queries.GetById;

public record GetExecutionByIdQuery(Guid Id) : IQuery<Result<ExecutionResponseDTO>>;

