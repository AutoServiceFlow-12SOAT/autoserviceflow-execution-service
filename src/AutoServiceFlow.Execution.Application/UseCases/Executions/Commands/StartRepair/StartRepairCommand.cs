using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.StartRepair;

public record StartRepairCommand(Guid ExecutionId, string? DiagnosticNotes = null) : ICommand<Result<ExecutionResponseDTO>>;

