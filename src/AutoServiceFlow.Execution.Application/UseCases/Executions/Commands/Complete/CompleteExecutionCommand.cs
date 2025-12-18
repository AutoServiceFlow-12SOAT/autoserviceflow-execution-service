using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Complete;

public record CompleteExecutionCommand(Guid ExecutionId, CompleteExecutionDTO Request) : ICommand<Result<ExecutionResponseDTO>>;

