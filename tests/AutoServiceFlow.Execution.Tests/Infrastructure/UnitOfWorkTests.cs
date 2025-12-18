using AutoServiceFlow.Execution.Domain.Entities.TechnicianEntities;
using AutoServiceFlow.Execution.Infrastructure.Persistence;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Context;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceFlow.Execution.Tests.Infrastructure;

public class UnitOfWorkTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly UnitOfWork _unitOfWork;

    public UnitOfWorkTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _unitOfWork = new UnitOfWork(_context);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldSaveChanges()
    {
        var technician = Technician.Create("Test Tech", "Spec");
        await _context.Technicians.AddAsync(technician);

        await _unitOfWork.SaveChangesAsync();

        var result = await _context.Technicians.FirstOrDefaultAsync(t => t.Id == technician.Id);
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task SaveChangesAsync_WithNoChanges_ShouldReturnZero()
    {
        var result = await _unitOfWork.SaveChangesAsync();

        result.Should().Be(0);
    }

    [Fact]
    public async Task SaveChangesAsync_WithMultipleEntities_ShouldSaveAll()
    {
        var technician1 = Technician.Create("Tech 1", "Spec 1");
        var technician2 = Technician.Create("Tech 2", "Spec 2");

        await _context.Technicians.AddRangeAsync(technician1, technician2);

        var savedCount = await _unitOfWork.SaveChangesAsync();

        savedCount.Should().Be(2);
    }

    [Fact]
    public async Task SaveChangesAsync_WithCancellationToken_ShouldRespectToken()
    {
        var technician = Technician.Create("Test Tech", "Spec");
        await _context.Technicians.AddAsync(technician);

        using var cts = new CancellationTokenSource();
        
        var result = await _unitOfWork.SaveChangesAsync(cts.Token);

        result.Should().BeGreaterThan(0);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
