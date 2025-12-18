using AutoServiceFlow.Execution.Domain.Entities.TechnicianEntities;
using AutoServiceFlow.Execution.Domain.Enums;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Context;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Repositories.TechnicianRepositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceFlow.Execution.Tests.Infrastructure.Repositories;

public class TechnicianRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly TechnicianRepository _repository;

    public TechnicianRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _repository = new TechnicianRepository(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldAddTechnician()
    {
        var technician = Technician.Create("Roberto Souza", "Engine Specialist");

        await _repository.AddAsync(technician);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(technician.Id);
        result.Should().NotBeNull();
        result!.Name.Value.Should().Be("Roberto Souza");
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnTechnician()
    {
        var technician = Technician.Create("Fernanda Lima", "Electrical Systems");

        await _context.Technicians.AddAsync(technician);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(technician.Id);

        result.Should().NotBeNull();
        result!.Name.Value.Should().Be("Fernanda Lima");
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ShouldReturnNull()
    {
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllActiveTechnicians()
    {
        var technician1 = Technician.Create("Tech 1", "Spec 1");
        var technician2 = Technician.Create("Tech 2", "Spec 2");

        await _context.Technicians.AddRangeAsync(technician1, technician2);
        await _context.SaveChangesAsync();

        var result = await _repository.GetAllAsync();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByStatusAsync_ShouldReturnTechniciansWithStatus()
    {
        var technician1 = Technician.Create("Available Tech", "Spec");
        var technician2 = Technician.Create("Busy Tech", "Spec");
        technician2.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());

        await _context.Technicians.AddRangeAsync(technician1, technician2);
        await _context.SaveChangesAsync();

        var availableResult = await _repository.GetByStatusAsync(TechnicianStatus.Available);
        var busyResult = await _repository.GetByStatusAsync(TechnicianStatus.Busy);

        availableResult.Should().HaveCount(1);
        busyResult.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetAvailableAsync_ShouldReturnOnlyAvailableTechnicians()
    {
        var technician1 = Technician.Create("Available 1", "Spec 1");
        var technician2 = Technician.Create("Busy", "Spec 2");
        technician2.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());

        await _context.Technicians.AddRangeAsync(technician1, technician2);
        await _context.SaveChangesAsync();

        var result = await _repository.GetAvailableAsync();

        result.Should().HaveCount(1);
        result.First().Name.Value.Should().Be("Available 1");
    }

    [Fact]
    public async Task Update_ShouldUpdateTechnician()
    {
        var technician = Technician.Create("Tech", "Spec");

        await _context.Technicians.AddAsync(technician);
        await _context.SaveChangesAsync();

        technician.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());
        _repository.Update(technician);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(technician.Id);
        result!.Status.Should().Be(TechnicianStatus.Busy);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
