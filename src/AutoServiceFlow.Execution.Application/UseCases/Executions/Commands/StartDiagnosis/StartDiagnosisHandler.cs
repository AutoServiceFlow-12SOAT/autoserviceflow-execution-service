using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.StartDiagnosis;

public class StartDiagnosisHandler : ICommandHandler<StartDiagnosisCommand, Result<ExecutionResponseDTO>>
{
    private readonly IExecutionRepository _executionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StartDiagnosisHandler(IExecutionRepository executionRepository, IUnitOfWork unitOfWork)
    {
        _executionRepository = executionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ExecutionResponseDTO>> Handle(StartDiagnosisCommand command, CancellationToken ct)
    {
        var execution = await _executionRepository.GetByIdAsync(command.ExecutionId, ct);
        if (execution is null)
            return Result<ExecutionResponseDTO>.Failure("Execução não encontrada.");

        try
        {
            execution.StartDiagnosis();
        }
        catch (InvalidOperationException ex)
        {
            return Result<ExecutionResponseDTO>.Failure(ex.Message);
        }

        _executionRepository.Update(execution);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<ExecutionResponseDTO>.Success(MapToResponse(execution));
    }

    private static ExecutionResponseDTO MapToResponse(ServiceExecution e) => new(
        e.Id,
        e.Code.Value,
        e.OrderId,
        e.OrderCode,
        e.ClientId,
        e.ClientName,
        e.VehicleId,
        e.VehicleDescription,
        e.BudgetId,
        e.BudgetCode,
        e.TechnicianId,
        e.TechnicianName,
        e.WorkstationId,
        e.WorkstationName,
        e.Status.ToString(),
        e.Priority,
        e.ProgressPercent,
        e.DiagnosticNotes.Value,
        e.RepairNotes,
        e.FailureReason,
        e.CreatedAt,
        e.AssignedAt,
        e.StartedAt,
        e.CompletedAt,
        e.EstimatedCompletionAt
    );
}

