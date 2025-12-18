using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Fail;

public record FailExecutionCommand(Guid ExecutionId, FailExecutionRequestDTO Request)
    : ICommand<Result<ExecutionResponseDTO>>;

