using AutoServiceFlow.Execution.Domain.Entities.WorkstationEntities;
using AutoServiceFlow.Execution.Domain.Enums;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Context;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Repositories.WorkstationRepositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceFlow.Execution.Tests.Infrastructure.Repositories;

public class WorkstationRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly WorkstationRepository _repository;

    public WorkstationRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _repository = new WorkstationRepository(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldAddWorkstation()
    {
        var workstation = Workstation.Create("Bay 1", "Main service bay");

        await _repository.AddAsync(workstation);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(workstation.Id);
        result.Should().NotBeNull();
        result!.Name.Value.Should().Be("Bay 1");
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnWorkstation()
    {
        var workstation = Workstation.Create("Bay 2", "Secondary bay");

        await _context.Workstations.AddAsync(workstation);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(workstation.Id);

        result.Should().NotBeNull();
        result!.Name.Value.Should().Be("Bay 2");
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ShouldReturnNull()
    {
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllActiveWorkstations()
    {
        var workstation1 = Workstation.Create("Bay 1", "Desc 1");
        var workstation2 = Workstation.Create("Bay 2", "Desc 2");

        await _context.Workstations.AddRangeAsync(workstation1, workstation2);
        await _context.SaveChangesAsync();

        var result = await _repository.GetAllAsync();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByStatusAsync_ShouldReturnWorkstationsWithStatus()
    {
        var workstation1 = Workstation.Create("Available Bay", "Desc");
        var workstation2 = Workstation.Create("InUse Bay", "Desc");
        workstation2.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());

        await _context.Workstations.AddRangeAsync(workstation1, workstation2);
        await _context.SaveChangesAsync();

        var availableResult = await _repository.GetByStatusAsync(WorkstationStatus.Available);
        var inUseResult = await _repository.GetByStatusAsync(WorkstationStatus.InUse);

        availableResult.Should().HaveCount(1);
        inUseResult.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetAvailableAsync_ShouldReturnOnlyAvailableWorkstations()
    {
        var workstation1 = Workstation.Create("Available Bay", "Desc 1");
        var workstation2 = Workstation.Create("InUse Bay", "Desc 2");
        workstation2.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());

        await _context.Workstations.AddRangeAsync(workstation1, workstation2);
        await _context.SaveChangesAsync();

        var result = await _repository.GetAvailableAsync();

        result.Should().HaveCount(1);
        result.First().Name.Value.Should().Be("Available Bay");
    }

    [Fact]
    public async Task Update_ShouldUpdateWorkstation()
    {
        var workstation = Workstation.Create("Bay", "Desc");

        await _context.Workstations.AddAsync(workstation);
        await _context.SaveChangesAsync();

        workstation.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());
        _repository.Update(workstation);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(workstation.Id);
        result!.Status.Should().Be(WorkstationStatus.InUse);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
