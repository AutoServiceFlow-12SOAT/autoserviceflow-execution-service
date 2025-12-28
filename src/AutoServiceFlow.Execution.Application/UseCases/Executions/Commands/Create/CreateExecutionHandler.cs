using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;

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

        return Result<ExecutionResponseDto>.Success(ExecutionMapper.ToResponse(execution));
    }
}

