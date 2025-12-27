using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Technicians;
using AutoServiceFlow.Execution.Domain.Entities.TechnicianEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;

namespace AutoServiceFlow.Execution.Application.UseCases.Technicians.Commands.Create;

public class CreateTechnicianHandler : ICommandHandler<CreateTechnicianCommand, Result<TechnicianResponseDto>>
{
    private readonly ITechnicianRepository _technicianRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTechnicianHandler(ITechnicianRepository technicianRepository, IUnitOfWork unitOfWork)
    {
        _technicianRepository = technicianRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<TechnicianResponseDto>> Handle(CreateTechnicianCommand command, CancellationToken ct)
    {
        var technician = Technician.Create(command.Request.Name, command.Request.Specialization);

        await _technicianRepository.AddAsync(technician, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<TechnicianResponseDto>.Success(MapToResponse(technician));
    }

    private static TechnicianResponseDto MapToResponse(Technician t) => new(
        t.Id,
        t.Name.Value,
        t.Specialization,
        t.Status.ToString(),
        t.CurrentExecutionId,
        t.CurrentWorkstationId,
        t.IsActive,
        t.CreatedAt,
        t.LastActivityAt
    );
}

