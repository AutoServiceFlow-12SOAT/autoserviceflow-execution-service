using AutoServiceFlow.Execution.Application.UseCases.Executions.Queries.List;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Enums;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using FluentAssertions;
using NSubstitute;

namespace AutoServiceFlow.Execution.Tests.Application.UseCases.Executions;

public class ListExecutionsHandlerTests
{
    private readonly IExecutionRepository _executionRepository;
    private readonly ListExecutionsHandler _handler;

    public ListExecutionsHandlerTests()
    {
        _executionRepository = Substitute.For<IExecutionRepository>();
        _handler = new ListExecutionsHandler(_executionRepository);
    }

    [Fact]
    public async Task Handle_ShouldReturnPaginatedList()
    {
        var executions = new List<ServiceExecution>
        {
            CreateExecution("ORD-001"),
            CreateExecution("ORD-002")
        };
        var query = new ListExecutionsQuery(1, 10, null);
        
        _executionRepository.GetPagedAsync(1, 10, null, Arg.Any<CancellationToken>())
            .Returns((executions, 2));

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(10);
        result.TotalCount.Should().Be(2);
    }

    [Fact]
    public async Task Handle_WithStatusFilter_ShouldPassToRepository()
    {
        var query = new ListExecutionsQuery(1, 10, ExecutionStatus.InQueue);
        
        _executionRepository.GetPagedAsync(1, 10, ExecutionStatus.InQueue, Arg.Any<CancellationToken>())
            .Returns((new List<ServiceExecution>(), 0));

        await _handler.Handle(query, CancellationToken.None);

        await _executionRepository.Received(1).GetPagedAsync(1, 10, ExecutionStatus.InQueue, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithEmptyResult_ShouldReturnEmptyList()
    {
        var query = new ListExecutionsQuery(1, 10, null);
        
        _executionRepository.GetPagedAsync(1, 10, null, Arg.Any<CancellationToken>())
            .Returns((new List<ServiceExecution>(), 0));

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
    }

    [Fact]
    public async Task Handle_ShouldCalculateTotalPagesCorrectly()
    {
        var executions = new List<ServiceExecution> { CreateExecution("ORD-001") };
        var query = new ListExecutionsQuery(1, 10, null);
        
        _executionRepository.GetPagedAsync(1, 10, null, Arg.Any<CancellationToken>())
            .Returns((executions, 25));

        var result = await _handler.Handle(query, CancellationToken.None);

        result.TotalPages.Should().Be(3);
    }

    private static ServiceExecution CreateExecution(string orderCode)
    {
        return ServiceExecution.Create(
            Guid.NewGuid(), orderCode,
            Guid.NewGuid(), "Client",
            Guid.NewGuid(), "Vehicle",
            Guid.NewGuid(), "BUD-001"
        );
    }
}
