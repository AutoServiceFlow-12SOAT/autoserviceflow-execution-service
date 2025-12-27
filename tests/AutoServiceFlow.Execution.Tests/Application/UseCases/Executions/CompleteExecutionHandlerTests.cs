using AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;
using AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Complete;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Entities.TechnicianEntities;
using AutoServiceFlow.Execution.Domain.Entities.WorkstationEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;
using FluentAssertions;
using MassTransit;
using NSubstitute;

namespace AutoServiceFlow.Execution.Tests.Application.UseCases.Executions;

public class CompleteExecutionHandlerTests
{
    private readonly IExecutionRepository _executionRepository;
    private readonly ITechnicianRepository _technicianRepository;
    private readonly IWorkstationRepository _workstationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly CompleteExecutionHandler _handler;

    public CompleteExecutionHandlerTests()
    {
        _executionRepository = Substitute.For<IExecutionRepository>();
        _technicianRepository = Substitute.For<ITechnicianRepository>();
        _workstationRepository = Substitute.For<IWorkstationRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _publishEndpoint = Substitute.For<IPublishEndpoint>();
        _handler = new CompleteExecutionHandler(
            _executionRepository,
            _technicianRepository,
            _workstationRepository,
            _unitOfWork,
            _publishEndpoint);
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldCompleteExecution()
    {
        var execution = CreateInRepairExecution();
        var technician = Technician.Create("Marcos", "Motor");
        technician.AssignToExecution(execution.Id, Guid.NewGuid());
        var workstation = Workstation.Create("Box 01", "Elevador");
        workstation.AssignToExecution(execution.Id, technician.Id);

        _executionRepository.GetByIdAsync(execution.Id, Arg.Any<CancellationToken>()).Returns(execution);
        _technicianRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(technician);
        _workstationRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(workstation);

        var request = new CompleteExecutionDto("Serviço finalizado com sucesso");
        var result = await _handler.Handle(new CompleteExecutionCommand(execution.Id, request), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be("Completed");
        result.Value.ProgressPercent.Should().Be(100);
    }

    [Fact]
    public async Task Handle_WhenExecutionNotFound_ShouldReturnFailure()
    {
        _executionRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((ServiceExecution?)null);

        var request = new CompleteExecutionDto("Notas");
        var result = await _handler.Handle(new CompleteExecutionCommand(Guid.NewGuid(), request), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Execução não encontrada");
    }

    [Fact]
    public async Task Handle_WhenExecutionNotInRepair_ShouldReturnFailure()
    {
        var execution = ServiceExecution.Create(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", 3);

        _executionRepository.GetByIdAsync(execution.Id, Arg.Any<CancellationToken>()).Returns(execution);

        var request = new CompleteExecutionDto("Notas");
        var result = await _handler.Handle(new CompleteExecutionCommand(execution.Id, request), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
    }

    private static ServiceExecution CreateInRepairExecution()
    {
        var execution = ServiceExecution.Create(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", 3);

        execution.AssignTo(Guid.NewGuid(), "Técnico", Guid.NewGuid(), "Box 01");
        execution.StartDiagnosis();
        execution.StartRepair();

        return execution;
    }
}
