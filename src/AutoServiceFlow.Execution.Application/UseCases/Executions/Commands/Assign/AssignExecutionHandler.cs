using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Assign;

public class AssignExecutionHandler : ICommandHandler<AssignExecutionCommand, Result<ExecutionResponseDTO>>
{
    private readonly IExecutionRepository _executionRepository;
    private readonly ITechnicianRepository _technicianRepository;
    private readonly IWorkstationRepository _workstationRepository;
    private readonly IExecutionQueueService _queueService;
    private readonly IUnitOfWork _unitOfWork;

    public AssignExecutionHandler(
        IExecutionRepository executionRepository,
        ITechnicianRepository technicianRepository,
        IWorkstationRepository workstationRepository,
        IExecutionQueueService queueService,
        IUnitOfWork unitOfWork)
    {
        _executionRepository = executionRepository;
        _technicianRepository = technicianRepository;
        _workstationRepository = workstationRepository;
        _queueService = queueService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ExecutionResponseDTO>> Handle(AssignExecutionCommand command, CancellationToken ct)
    {
        var execution = await _executionRepository.GetByIdAsync(command.ExecutionId, ct);
        if (execution is null)
            return Result<ExecutionResponseDTO>.Failure("Execução não encontrada.");

        var technician = await _technicianRepository.GetByIdAsync(command.Request.TechnicianId, ct);
        if (technician is null)
            return Result<ExecutionResponseDTO>.Failure("Técnico não encontrado.");

        var workstation = await _workstationRepository.GetByIdAsync(command.Request.WorkstationId, ct);
        if (workstation is null)
            return Result<ExecutionResponseDTO>.Failure("Estação de trabalho não encontrada.");

        execution.AssignTo(technician.Id, technician.Name.Value, workstation.Id, workstation.Name.Value);
        technician.AssignToExecution(execution.Id, workstation.Id);
        workstation.AssignToExecution(execution.Id, technician.Id);

        _executionRepository.Update(execution);
        _technicianRepository.Update(technician);
        _workstationRepository.Update(workstation);

        await _unitOfWork.SaveChangesAsync(ct);
        await _queueService.RemoveAsync(execution.Id, ct);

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

