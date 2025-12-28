using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Queries.GetById;

public class GetExecutionByIdHandler : IQueryHandler<GetExecutionByIdQuery, Result<ExecutionResponseDto>>
{
    private readonly IExecutionRepository _executionRepository;

    public GetExecutionByIdHandler(IExecutionRepository executionRepository)
    {
        _executionRepository = executionRepository;
    }

    public async Task<Result<ExecutionResponseDto>> Handle(GetExecutionByIdQuery query, CancellationToken ct)
    {
        var execution = await _executionRepository.GetByIdAsync(query.Id, ct);
        if (execution is null)
            return Result<ExecutionResponseDto>.Failure("Execução não encontrada.");

        return Result<ExecutionResponseDto>.Success(ExecutionMapper.ToResponse(execution));
    }
}

