using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.StartDiagnosis;

public class StartDiagnosisHandler : ICommandHandler<StartDiagnosisCommand, Result<ExecutionResponseDto>>
{
    private readonly IExecutionRepository _executionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StartDiagnosisHandler(IExecutionRepository executionRepository, IUnitOfWork unitOfWork)
    {
        _executionRepository = executionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ExecutionResponseDto>> Handle(StartDiagnosisCommand command, CancellationToken ct)
    {
        var execution = await _executionRepository.GetByIdAsync(command.ExecutionId, ct);
        if (execution is null)
            return Result<ExecutionResponseDto>.Failure("Execução não encontrada.");

        try
        {
            execution.StartDiagnosis();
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

