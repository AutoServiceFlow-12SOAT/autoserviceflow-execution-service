using AutoServiceFlow.Execution.Application.UseCases.Queue.Queries.GetQueue;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using FluentAssertions;
using NSubstitute;

namespace AutoServiceFlow.Execution.Tests.Application.UseCases.Queue;

public class GetQueueHandlerTests
{
    private readonly IExecutionRepository _executionRepository;
    private readonly IExecutionQueueService _queueService;
    private readonly GetQueueHandler _handler;

    public GetQueueHandlerTests()
    {
        _executionRepository = Substitute.For<IExecutionRepository>();
        _queueService = Substitute.For<IExecutionQueueService>();
        _handler = new GetQueueHandler(_executionRepository, _queueService);
    }

    [Fact]
    public async Task Handle_WithEmptyQueue_ShouldReturnEmptyList()
    {
        var query = new GetQueueQuery(10);
        _queueService.PeekAsync(10, Arg.Any<CancellationToken>()).Returns(new List<Guid>());
        _queueService.GetQueueLengthAsync(Arg.Any<CancellationToken>()).Returns(0);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
    }

    [Fact]
    public async Task Handle_WithQueuedExecutions_ShouldReturnCorrectItems()
    {
        var executionId = Guid.NewGuid();
        var execution = CreateExecution();
        var query = new GetQueueQuery(10);
        
        _queueService.PeekAsync(10, Arg.Any<CancellationToken>()).Returns(new List<Guid> { executionId });
        _queueService.GetQueueLengthAsync(Arg.Any<CancellationToken>()).Returns(1);
        _executionRepository.GetByIdAsync(executionId, Arg.Any<CancellationToken>()).Returns(execution);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Items.Should().HaveCount(1);
        result.TotalCount.Should().Be(1);
        result.Items.First().Position.Should().Be(1);
    }

    [Fact]
    public async Task Handle_WithMultipleExecutions_ShouldAssignCorrectPositions()
    {
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();
        var execution1 = CreateExecution();
        var execution2 = CreateExecution();
        var query = new GetQueueQuery(10);
        
        _queueService.PeekAsync(10, Arg.Any<CancellationToken>()).Returns(new List<Guid> { id1, id2 });
        _queueService.GetQueueLengthAsync(Arg.Any<CancellationToken>()).Returns(2);
        _executionRepository.GetByIdAsync(id1, Arg.Any<CancellationToken>()).Returns(execution1);
        _executionRepository.GetByIdAsync(id2, Arg.Any<CancellationToken>()).Returns(execution2);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Items.Should().HaveCount(2);
        result.Items.First().Position.Should().Be(1);
        result.Items.Last().Position.Should().Be(2);
    }

    [Fact]
    public async Task Handle_WhenExecutionNotFound_ShouldSkipIt()
    {
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();
        var execution = CreateExecution();
        var query = new GetQueueQuery(10);
        
        _queueService.PeekAsync(10, Arg.Any<CancellationToken>()).Returns(new List<Guid> { id1, id2 });
        _queueService.GetQueueLengthAsync(Arg.Any<CancellationToken>()).Returns(2);
        _executionRepository.GetByIdAsync(id1, Arg.Any<CancellationToken>()).Returns((ServiceExecution?)null);
        _executionRepository.GetByIdAsync(id2, Arg.Any<CancellationToken>()).Returns(execution);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Items.Should().HaveCount(1);
    }

    private static ServiceExecution CreateExecution()
    {
        return ServiceExecution.Create(
            Guid.NewGuid(), "ORD-001",
            Guid.NewGuid(), "Client",
            Guid.NewGuid(), "Vehicle",
            Guid.NewGuid(), "BUD-001"
        );
    }
}
