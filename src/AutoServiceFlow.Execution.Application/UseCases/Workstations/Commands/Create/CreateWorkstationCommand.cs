using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Workstations;

namespace AutoServiceFlow.Execution.Application.UseCases.Workstations.Commands.Create;

public record CreateWorkstationCommand(CreateWorkstationDto Request) : ICommand<Result<WorkstationResponseDto>>;

