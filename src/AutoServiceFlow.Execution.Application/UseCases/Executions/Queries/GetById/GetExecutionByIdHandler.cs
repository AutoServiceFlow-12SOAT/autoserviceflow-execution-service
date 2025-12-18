using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Queries.GetById;

public class GetExecutionByIdHandler : IQueryHandler<GetExecutionByIdQuery, Result<ExecutionResponseDTO>>
{
    private readonly IExecutionRepository _executionRepository;

    public GetExecutionByIdHandler(IExecutionRepository executionRepository)
    {
        _executionRepository = executionRepository;
    }

    public async Task<Result<ExecutionResponseDTO>> Handle(GetExecutionByIdQuery query, CancellationToken ct)
    {
        var execution = await _executionRepository.GetByIdAsync(query.Id, ct);
        if (execution is null)
            return Result<ExecutionResponseDTO>.Failure("Execução não encontrada.");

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

