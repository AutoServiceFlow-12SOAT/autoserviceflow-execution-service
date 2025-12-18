using AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.StartDiagnosis;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using FluentAssertions;
using NSubstitute;

namespace AutoServiceFlow.Execution.Tests.Application.UseCases.Executions;

public class StartDiagnosisHandlerTests
{
    private readonly IExecutionRepository _executionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly StartDiagnosisHandler _handler;

    public StartDiagnosisHandlerTests()
    {
        _executionRepository = Substitute.For<IExecutionRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _handler = new StartDiagnosisHandler(_executionRepository, _unitOfWork);
    }

    [Fact]
    public async Task Handle_WithNonExistentExecution_ShouldReturnFailure()
    {
        var command = new StartDiagnosisCommand(Guid.NewGuid());
        _executionRepository.GetByIdAsync(command.ExecutionId, Arg.Any<CancellationToken>())
            .Returns((ServiceExecution?)null);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("não encontrada");
    }

    [Fact]
    public async Task Handle_WithAssignedExecution_ShouldStartDiagnosisSuccessfully()
    {
        var executionId = Guid.NewGuid();
        var execution = CreateAssignedExecution();
        var command = new StartDiagnosisCommand(executionId);
        
        _executionRepository.GetByIdAsync(executionId, Arg.Any<CancellationToken>())
            .Returns(execution);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        _executionRepository.Received(1).Update(Arg.Any<ServiceExecution>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithInQueueExecution_ShouldReturnFailure()
    {
        var executionId = Guid.NewGuid();
        var execution = CreateInQueueExecution();
        var command = new StartDiagnosisCommand(executionId);
        
        _executionRepository.GetByIdAsync(executionId, Arg.Any<CancellationToken>())
            .Returns(execution);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
    }

    private static ServiceExecution CreateInQueueExecution()
    {
        return ServiceExecution.Create(
            Guid.NewGuid(), "ORD-001",
            Guid.NewGuid(), "Client Name",
            Guid.NewGuid(), "Vehicle Description",
            Guid.NewGuid(), "BUD-001"
        );
    }

    private static ServiceExecution CreateAssignedExecution()
    {
        var execution = ServiceExecution.Create(
            Guid.NewGuid(), "ORD-001",
            Guid.NewGuid(), "Client Name",
            Guid.NewGuid(), "Vehicle Description",
            Guid.NewGuid(), "BUD-001"
        );
        execution.AssignTo(Guid.NewGuid(), "Technician", Guid.NewGuid(), "Workstation");
        return execution;
    }
}
