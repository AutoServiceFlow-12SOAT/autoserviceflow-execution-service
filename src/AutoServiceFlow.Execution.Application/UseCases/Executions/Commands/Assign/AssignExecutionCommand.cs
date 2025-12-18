using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Assign;

public record AssignExecutionCommand(Guid ExecutionId, AssignExecutionDTO Request) : ICommand<Result<ExecutionResponseDTO>>;

