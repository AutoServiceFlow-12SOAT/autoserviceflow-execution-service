using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Technicians;

namespace AutoServiceFlow.Execution.Application.UseCases.Technicians.Commands.Create;

public record CreateTechnicianCommand(CreateTechnicianDTO Request) : ICommand<Result<TechnicianResponseDTO>>;

