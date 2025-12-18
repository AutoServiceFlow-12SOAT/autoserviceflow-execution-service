using AutoServiceFlow.Execution.Application.UseCases.Executions.Queries.GetById;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using FluentAssertions;
using NSubstitute;

namespace AutoServiceFlow.Execution.Tests.Application.UseCases.Executions;

public class GetExecutionByIdHandlerTests
{
    private readonly IExecutionRepository _executionRepository;
    private readonly GetExecutionByIdHandler _handler;

    public GetExecutionByIdHandlerTests()
    {
        _executionRepository = Substitute.For<IExecutionRepository>();
        _handler = new GetExecutionByIdHandler(_executionRepository);
    }

    [Fact]
    public async Task Handle_WithExistingExecution_ShouldReturnSuccess()
    {
        var executionId = Guid.NewGuid();
        var execution = CreateExecution();
        var query = new GetExecutionByIdQuery(executionId);
        
        _executionRepository.GetByIdAsync(executionId, Arg.Any<CancellationToken>())
            .Returns(execution);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.OrderCode.Should().Be("ORD-001");
    }

    [Fact]
    public async Task Handle_WithNonExistentExecution_ShouldReturnFailure()
    {
        var query = new GetExecutionByIdQuery(Guid.NewGuid());
        _executionRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((ServiceExecution?)null);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("não encontrada");
    }

    [Fact]
    public async Task Handle_ShouldMapAllFieldsCorrectly()
    {
        var executionId = Guid.NewGuid();
        var execution = CreateExecutionWithResources();
        var query = new GetExecutionByIdQuery(executionId);
        
        _executionRepository.GetByIdAsync(executionId, Arg.Any<CancellationToken>())
            .Returns(execution);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.ClientName.Should().Be("Test Client");
        result.Value.VehicleDescription.Should().Be("Test Vehicle");
        result.Value.TechnicianName.Should().Be("Test Technician");
        result.Value.WorkstationName.Should().Be("Test Workstation");
    }

    private static ServiceExecution CreateExecution()
    {
        return ServiceExecution.Create(
            Guid.NewGuid(), "ORD-001",
            Guid.NewGuid(), "Test Client",
            Guid.NewGuid(), "Test Vehicle",
            Guid.NewGuid(), "BUD-001"
        );
    }

    private static ServiceExecution CreateExecutionWithResources()
    {
        var execution = ServiceExecution.Create(
            Guid.NewGuid(), "ORD-001",
            Guid.NewGuid(), "Test Client",
            Guid.NewGuid(), "Test Vehicle",
            Guid.NewGuid(), "BUD-001"
        );
        execution.AssignTo(Guid.NewGuid(), "Test Technician", Guid.NewGuid(), "Test Workstation");
        return execution;
    }
}
