using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Create;

public record CreateExecutionCommand(CreateExecutionDTO Request) : ICommand<Result<ExecutionResponseDTO>>;

