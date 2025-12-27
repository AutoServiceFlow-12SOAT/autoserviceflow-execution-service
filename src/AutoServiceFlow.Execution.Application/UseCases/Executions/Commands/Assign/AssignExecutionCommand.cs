using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Assign;

public record AssignExecutionCommand(Guid ExecutionId, AssignExecutionDto Request) : ICommand<Result<ExecutionResponseDto>>;

