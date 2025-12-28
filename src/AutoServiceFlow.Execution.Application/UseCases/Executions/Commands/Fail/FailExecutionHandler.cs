using AutoServiceFlow.Contracts.Events.Executions;
using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;
using MassTransit;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Fail;

public class FailExecutionHandler : ICommandHandler<FailExecutionCommand, Result<ExecutionResponseDto>>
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

    public async Task<Result<ExecutionResponseDto>> Handle(FailExecutionCommand command, CancellationToken ct)
    {
        var execution = await _executionRepository.GetByIdAsync(command.ExecutionId, ct);
        if (execution is null)
            return Result<ExecutionResponseDto>.Failure("Execução não encontrada.");

        try
        {
            execution.Fail(command.Request.Reason);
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

        return Result<ExecutionResponseDto>.Success(ExecutionMapper.ToResponse(execution));
    }
}

