using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Enums;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Context;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Repositories.ExecutionRepositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceFlow.Execution.Tests.Infrastructure.Repositories;

public class ExecutionRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly ExecutionRepository _repository;

    public ExecutionRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _repository = new ExecutionRepository(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldAddExecution()
    {
        var execution = ServiceExecution.Create(
            Guid.NewGuid(), "ORD-001",
            Guid.NewGuid(), "Carlos Silva",
            Guid.NewGuid(), "Honda Civic 2023",
            Guid.NewGuid(), "BUD-001",
            2);

        await _repository.AddAsync(execution);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(execution.Id);
        result.Should().NotBeNull();
        result!.Id.Should().Be(execution.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnExecution()
    {
        var execution = ServiceExecution.Create(
            Guid.NewGuid(), "ORD-002",
            Guid.NewGuid(), "Maria Santos",
            Guid.NewGuid(), "Toyota Corolla 2022",
            Guid.NewGuid(), "BUD-002",
            3);

        await _context.Executions.AddAsync(execution);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(execution.Id);

        result.Should().NotBeNull();
        result!.OrderCode.Should().Be("ORD-002");
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ShouldReturnNull()
    {
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByCodeAsync_WithValidCode_ShouldReturnExecution()
    {
        var execution = ServiceExecution.Create(
            Guid.NewGuid(), "ORD-003",
            Guid.NewGuid(), "Test Client",
            Guid.NewGuid(), "Test Vehicle",
            Guid.NewGuid(), "BUD-003",
            3);

        await _context.Executions.AddAsync(execution);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByCodeAsync(execution.Code.Value);

        result.Should().NotBeNull();
        result!.OrderCode.Should().Be("ORD-003");
    }

    [Fact]
    public async Task GetByOrderIdAsync_WithValidOrderId_ShouldReturnExecution()
    {
        var orderId = Guid.NewGuid();
        var execution = ServiceExecution.Create(
            orderId, "ORD-004",
            Guid.NewGuid(), "Test Client",
            Guid.NewGuid(), "Test Vehicle",
            Guid.NewGuid(), "BUD-004",
            3);

        await _context.Executions.AddAsync(execution);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByOrderIdAsync(orderId);

        result.Should().NotBeNull();
        result!.OrderId.Should().Be(orderId);
    }

    [Fact]
    public async Task GetByStatusAsync_ShouldReturnExecutionsWithStatus()
    {
        var execution1 = ServiceExecution.Create(
            Guid.NewGuid(), "ORD-005",
            Guid.NewGuid(), "Client 1",
            Guid.NewGuid(), "Vehicle 1",
            Guid.NewGuid(), "BUD-005",
            3);

        var execution2 = ServiceExecution.Create(
            Guid.NewGuid(), "ORD-006",
            Guid.NewGuid(), "Client 2",
            Guid.NewGuid(), "Vehicle 2",
            Guid.NewGuid(), "BUD-006",
            3);

        await _context.Executions.AddRangeAsync(execution1, execution2);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByStatusAsync(ExecutionStatus.InQueue);

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task Update_ShouldUpdateExecution()
    {
        var execution = ServiceExecution.Create(
            Guid.NewGuid(), "ORD-007",
            Guid.NewGuid(), "Client",
            Guid.NewGuid(), "Vehicle",
            Guid.NewGuid(), "BUD-007",
            3);

        await _context.Executions.AddAsync(execution);
        await _context.SaveChangesAsync();

        execution.UpdatePriority(1);
        _repository.Update(execution);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(execution.Id);
        result!.Priority.Should().Be(1);
    }

    [Fact]
    public async Task Delete_ShouldRemoveExecution()
    {
        var execution = ServiceExecution.Create(
            Guid.NewGuid(), "ORD-008",
            Guid.NewGuid(), "Client",
            Guid.NewGuid(), "Vehicle",
            Guid.NewGuid(), "BUD-008",
            3);

        await _context.Executions.AddAsync(execution);
        await _context.SaveChangesAsync();

        _repository.Delete(execution);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(execution.Id);
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetPagedAsync_ShouldReturnPagedResults()
    {
        for (int i = 0; i < 15; i++)
        {
            var execution = ServiceExecution.Create(
                Guid.NewGuid(), $"ORD-{100 + i}",
                Guid.NewGuid(), $"Client {i}",
                Guid.NewGuid(), $"Vehicle {i}",
                Guid.NewGuid(), $"BUD-{100 + i}",
                3);

            await _context.Executions.AddAsync(execution);
        }
        await _context.SaveChangesAsync();

        var (items, totalCount) = await _repository.GetPagedAsync(1, 10);

        items.Should().HaveCount(10);
        totalCount.Should().Be(15);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
