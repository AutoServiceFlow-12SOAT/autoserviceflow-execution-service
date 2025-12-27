using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Queries.GetById;

public record GetExecutionByIdQuery(Guid Id) : IQuery<Result<ExecutionResponseDto>>;

