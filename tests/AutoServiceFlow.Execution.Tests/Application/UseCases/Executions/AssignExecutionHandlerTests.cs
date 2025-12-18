using AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;
using AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Assign;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Entities.TechnicianEntities;
using AutoServiceFlow.Execution.Domain.Entities.WorkstationEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;
using FluentAssertions;
using NSubstitute;

namespace AutoServiceFlow.Execution.Tests.Application.UseCases.Executions;

public class AssignExecutionHandlerTests
{
    private readonly IExecutionRepository _executionRepository;
    private readonly ITechnicianRepository _technicianRepository;
    private readonly IWorkstationRepository _workstationRepository;
    private readonly IExecutionQueueService _queueService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly AssignExecutionHandler _handler;

    public AssignExecutionHandlerTests()
    {
        _executionRepository = Substitute.For<IExecutionRepository>();
        _technicianRepository = Substitute.For<ITechnicianRepository>();
        _workstationRepository = Substitute.For<IWorkstationRepository>();
        _queueService = Substitute.For<IExecutionQueueService>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _handler = new AssignExecutionHandler(
            _executionRepository,
            _technicianRepository,
            _workstationRepository,
            _queueService,
            _unitOfWork);
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldAssignExecution()
    {
        var execution = CreateExecution();
        var technician = Technician.Create("João", "Motor");
        var workstation = Workstation.Create("Box 01", "Elevador");

        _executionRepository.GetByIdAsync(execution.Id, Arg.Any<CancellationToken>()).Returns(execution);
        _technicianRepository.GetByIdAsync(technician.Id, Arg.Any<CancellationToken>()).Returns(technician);
        _workstationRepository.GetByIdAsync(workstation.Id, Arg.Any<CancellationToken>()).Returns(workstation);

        var request = new AssignExecutionDTO(technician.Id, workstation.Id);
        var result = await _handler.Handle(new AssignExecutionCommand(execution.Id, request), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be("Assigned");
    }

    [Fact]
    public async Task Handle_WhenExecutionNotFound_ShouldReturnFailure()
    {
        _executionRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((ServiceExecution?)null);

        var request = new AssignExecutionDTO(Guid.NewGuid(), Guid.NewGuid());
        var result = await _handler.Handle(new AssignExecutionCommand(Guid.NewGuid(), request), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Execução não encontrada");
    }

    [Fact]
    public async Task Handle_WhenTechnicianNotFound_ShouldReturnFailure()
    {
        var execution = CreateExecution();
        _executionRepository.GetByIdAsync(execution.Id, Arg.Any<CancellationToken>()).Returns(execution);
        _technicianRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Technician?)null);

        var request = new AssignExecutionDTO(Guid.NewGuid(), Guid.NewGuid());
        var result = await _handler.Handle(new AssignExecutionCommand(execution.Id, request), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Técnico não encontrado");
    }

    [Fact]
    public async Task Handle_WhenWorkstationNotFound_ShouldReturnFailure()
    {
        var execution = CreateExecution();
        var technician = Technician.Create("João", "Motor");

        _executionRepository.GetByIdAsync(execution.Id, Arg.Any<CancellationToken>()).Returns(execution);
        _technicianRepository.GetByIdAsync(technician.Id, Arg.Any<CancellationToken>()).Returns(technician);
        _workstationRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Workstation?)null);

        var request = new AssignExecutionDTO(technician.Id, Guid.NewGuid());
        var result = await _handler.Handle(new AssignExecutionCommand(execution.Id, request), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Estação de trabalho não encontrada");
    }

    private static ServiceExecution CreateExecution()
    {
        return ServiceExecution.Create(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", 3);
    }
}
