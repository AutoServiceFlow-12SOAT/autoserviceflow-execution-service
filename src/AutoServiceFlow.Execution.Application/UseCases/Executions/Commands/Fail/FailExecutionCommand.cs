using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Fail;

public record FailExecutionCommand(Guid ExecutionId, FailExecutionRequestDto Request)
    : ICommand<Result<ExecutionResponseDto>>;

