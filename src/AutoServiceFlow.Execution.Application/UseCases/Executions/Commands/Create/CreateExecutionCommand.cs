using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Create;

public record CreateExecutionCommand(CreateExecutionDto Request) : ICommand<Result<ExecutionResponseDto>>;

