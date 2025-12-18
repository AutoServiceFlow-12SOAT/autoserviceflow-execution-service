using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Workstations;

namespace AutoServiceFlow.Execution.Application.UseCases.Workstations.Commands.Create;

public record CreateWorkstationCommand(CreateWorkstationDTO Request) : ICommand<Result<WorkstationResponseDTO>>;

