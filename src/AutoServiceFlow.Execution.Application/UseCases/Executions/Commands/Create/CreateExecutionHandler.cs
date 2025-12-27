using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Create;

public class CreateExecutionHandler : ICommandHandler<CreateExecutionCommand, Result<ExecutionResponseDto>>
{
    private readonly IExecutionRepository _executionRepository;
    private readonly IExecutionQueueService _queueService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateExecutionHandler(
        IExecutionRepository executionRepository,
        IExecutionQueueService queueService,
        IUnitOfWork unitOfWork)
    {
        _executionRepository = executionRepository;
        _queueService = queueService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ExecutionResponseDto>> Handle(CreateExecutionCommand command, CancellationToken ct)
    {
        var req = command.Request;

        var existing = await _executionRepository.GetByOrderIdAsync(req.OrderId, ct);
        if (existing is not null)
            return Result<ExecutionResponseDto>.Failure("Já existe uma execução para esta ordem de serviço.");

        var execution = ServiceExecution.Create(
            req.OrderId,
            req.OrderCode,
            req.ClientId,
            req.ClientName,
            req.VehicleId,
            req.VehicleDescription,
            req.BudgetId,
            req.BudgetCode,
            req.Priority
        );

        await _executionRepository.AddAsync(execution, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        await _queueService.EnqueueAsync(execution.Id, execution.Priority, ct);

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

