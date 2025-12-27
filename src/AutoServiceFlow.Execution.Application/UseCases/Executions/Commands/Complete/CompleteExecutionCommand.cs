using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Complete;

public record CompleteExecutionCommand(Guid ExecutionId, CompleteExecutionDto Request) : ICommand<Result<ExecutionResponseDto>>;

