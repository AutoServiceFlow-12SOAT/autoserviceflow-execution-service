using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Technicians;

namespace AutoServiceFlow.Execution.Application.UseCases.Technicians.Commands.Create;

public record CreateTechnicianCommand(CreateTechnicianDto Request) : ICommand<Result<TechnicianResponseDto>>;

