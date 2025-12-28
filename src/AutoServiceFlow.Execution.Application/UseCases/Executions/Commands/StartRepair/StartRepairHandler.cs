using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.StartRepair;

public class StartRepairHandler : ICommandHandler<StartRepairCommand, Result<ExecutionResponseDto>>
{
    private readonly IExecutionRepository _executionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StartRepairHandler(IExecutionRepository executionRepository, IUnitOfWork unitOfWork)
    {
        _executionRepository = executionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ExecutionResponseDto>> Handle(StartRepairCommand command, CancellationToken ct)
    {
        var execution = await _executionRepository.GetByIdAsync(command.ExecutionId, ct);
        if (execution is null)
            return Result<ExecutionResponseDto>.Failure("Execução não encontrada.");

        try
        {
            if (!string.IsNullOrWhiteSpace(command.DiagnosticNotes))
                execution.CompleteDiagnosis(command.DiagnosticNotes);
            
            execution.StartRepair();
        }
        catch (InvalidOperationException ex)
        {
            return Result<ExecutionResponseDto>.Failure(ex.Message);
        }

        _executionRepository.Update(execution);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<ExecutionResponseDto>.Success(ExecutionMapper.ToResponse(execution));
    }
}

