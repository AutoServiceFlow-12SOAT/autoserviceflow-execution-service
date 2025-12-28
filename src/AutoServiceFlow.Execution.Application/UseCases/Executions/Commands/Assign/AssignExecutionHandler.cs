using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Assign;

public class AssignExecutionHandler : ICommandHandler<AssignExecutionCommand, Result<ExecutionResponseDto>>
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

    public async Task<Result<ExecutionResponseDto>> Handle(AssignExecutionCommand command, CancellationToken ct)
    {
        var execution = await _executionRepository.GetByIdAsync(command.ExecutionId, ct);
        if (execution is null)
            return Result<ExecutionResponseDto>.Failure("Execução não encontrada.");

        var technician = await _technicianRepository.GetByIdAsync(command.Request.TechnicianId, ct);
        if (technician is null)
            return Result<ExecutionResponseDto>.Failure("Técnico não encontrado.");

        var workstation = await _workstationRepository.GetByIdAsync(command.Request.WorkstationId, ct);
        if (workstation is null)
            return Result<ExecutionResponseDto>.Failure("Estação de trabalho não encontrada.");

        execution.AssignTo(technician.Id, technician.Name.Value, workstation.Id, workstation.Name.Value);
        technician.AssignToExecution(execution.Id, workstation.Id);
        workstation.AssignToExecution(execution.Id, technician.Id);

        _executionRepository.Update(execution);
        _technicianRepository.Update(technician);
        _workstationRepository.Update(workstation);

        await _unitOfWork.SaveChangesAsync(ct);
        await _queueService.RemoveAsync(execution.Id, ct);

        return Result<ExecutionResponseDto>.Success(ExecutionMapper.ToResponse(execution));
    }
}

