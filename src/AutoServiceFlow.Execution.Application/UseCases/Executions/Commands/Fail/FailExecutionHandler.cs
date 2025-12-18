using AutoServiceFlow.Contracts.Events.Executions;
using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;
using MassTransit;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Fail;

public class FailExecutionHandler : ICommandHandler<FailExecutionCommand, Result<ExecutionResponseDTO>>
{
    private readonly IExecutionRepository _executionRepository;
    private readonly ITechnicianRepository _technicianRepository;
    private readonly IWorkstationRepository _workstationRepository;
    private readonly IExecutionQueueService _queueService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPublishEndpoint _publishEndpoint;

    public FailExecutionHandler(
        IExecutionRepository executionRepository,
        ITechnicianRepository technicianRepository,
        IWorkstationRepository workstationRepository,
        IExecutionQueueService queueService,
        IUnitOfWork unitOfWork,
        IPublishEndpoint publishEndpoint)
    {
        _executionRepository = executionRepository;
        _technicianRepository = technicianRepository;
        _workstationRepository = workstationRepository;
        _queueService = queueService;
        _unitOfWork = unitOfWork;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Result<ExecutionResponseDTO>> Handle(FailExecutionCommand command, CancellationToken ct)
    {
        var execution = await _executionRepository.GetByIdAsync(command.ExecutionId, ct);
        if (execution is null)
            return Result<ExecutionResponseDTO>.Failure("Execução não encontrada.");

        try
        {
            execution.Fail(command.Request.Reason);
        }
        catch (InvalidOperationException ex)
        {
            return Result<ExecutionResponseDTO>.Failure(ex.Message);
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
        await _queueService.RemoveAsync(execution.Id, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        await _publishEndpoint.Publish(new ExecutionFailedEvent
        {
            ExecutionId = execution.Id,
            OrderId = execution.OrderId,
            OrderCode = execution.OrderCode,
            Reason = command.Request.Reason,
            FailedAt = DateTime.UtcNow,
            CorrelationId = Guid.NewGuid()
        }, ct);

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

