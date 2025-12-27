using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Workstations;
using AutoServiceFlow.Execution.Domain.Entities.WorkstationEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;

namespace AutoServiceFlow.Execution.Application.UseCases.Workstations.Commands.Create;

public class CreateWorkstationHandler : ICommandHandler<CreateWorkstationCommand, Result<WorkstationResponseDto>>
{
    private readonly IWorkstationRepository _workstationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateWorkstationHandler(IWorkstationRepository workstationRepository, IUnitOfWork unitOfWork)
    {
        _workstationRepository = workstationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<WorkstationResponseDto>> Handle(CreateWorkstationCommand command, CancellationToken ct)
    {
        var workstation = Workstation.Create(command.Request.Name, command.Request.Description);

        await _workstationRepository.AddAsync(workstation, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<WorkstationResponseDto>.Success(MapToResponse(workstation));
    }

    private static WorkstationResponseDto MapToResponse(Workstation w) => new(
        w.Id,
        w.Name.Value,
        w.Description,
        w.Status.ToString(),
        w.CurrentExecutionId,
        w.CurrentTechnicianId,
        w.IsActive,
        w.CreatedAt
    );
}

