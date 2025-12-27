using AutoServiceFlow.Contracts.Events.Executions;
using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;
using MassTransit;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Complete;

public class CompleteExecutionHandler : ICommandHandler<CompleteExecutionCommand, Result<ExecutionResponseDto>>
{
    private readonly IExecutionRepository _executionRepository;
    private readonly ITechnicianRepository _technicianRepository;
    private readonly IWorkstationRepository _workstationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPublishEndpoint _publishEndpoint;

    public CompleteExecutionHandler(
        IExecutionRepository executionRepository,
        ITechnicianRepository technicianRepository,
        IWorkstationRepository workstationRepository,
        IUnitOfWork unitOfWork,
        IPublishEndpoint publishEndpoint)
    {
        _executionRepository = executionRepository;
        _technicianRepository = technicianRepository;
        _workstationRepository = workstationRepository;
        _unitOfWork = unitOfWork;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Result<ExecutionResponseDto>> Handle(CompleteExecutionCommand command, CancellationToken ct)
    {
        var execution = await _executionRepository.GetByIdAsync(command.ExecutionId, ct);
        if (execution is null)
            return Result<ExecutionResponseDto>.Failure("Execução não encontrada.");

        try
        {
            execution.Complete(command.Request.FinalNotes);
        }
        catch (InvalidOperationException ex)
        {
            return Result<ExecutionResponseDto>.Failure(ex.Message);
        }

        if (execution.TechnicianId.HasValue)
        {
            var technician = await _technicianRepository.GetByIdAsync(execution.TechnicianId.Value, ct);
            technician?.ReleaseFromExecution();
            if (technician != null) _technicianRepository.Update(technician);
        }

        if (execution.WorkstationId.HasValue)
        {
            var workstation = await _workstationRepository.GetByIdAsync(execution.WorkstationId.Value, ct);
            workstation?.Release();
            if (workstation != null) _workstationRepository.Update(workstation);
        }

        _executionRepository.Update(execution);
        await _unitOfWork.SaveChangesAsync(ct);

        await _publishEndpoint.Publish(new ExecutionCompletedEvent
        {
            ExecutionId = execution.Id,
            ExecutionCode = execution.Code.Value,
            OrderId = execution.OrderId,
            OrderCode = execution.OrderCode,
            ClientId = execution.ClientId,
            ClientName = execution.ClientName,
            TechnicianId = execution.TechnicianId,
            TechnicianName = execution.TechnicianName,
            FinalNotes = command.Request.FinalNotes,
            CompletedAt = execution.CompletedAt ?? DateTime.UtcNow,
            CorrelationId = Guid.NewGuid()
        }, ct);

        return Result<ExecutionResponseDto>.Success(MapToResponse(execution));
    }

    private static ExecutionResponseDto MapToResponse(ServiceExecution e) => new(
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
