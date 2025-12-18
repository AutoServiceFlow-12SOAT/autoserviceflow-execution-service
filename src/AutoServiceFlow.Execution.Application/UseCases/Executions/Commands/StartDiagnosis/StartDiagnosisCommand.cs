using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.StartDiagnosis;

public record StartDiagnosisCommand(Guid ExecutionId) : ICommand<Result<ExecutionResponseDTO>>;

