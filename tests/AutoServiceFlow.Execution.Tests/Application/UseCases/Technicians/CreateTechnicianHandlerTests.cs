using AutoServiceFlow.Execution.Application.Contracts.Dtos.Technicians;
using AutoServiceFlow.Execution.Application.UseCases.Technicians.Commands.Create;
using AutoServiceFlow.Execution.Domain.Entities.TechnicianEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;
using FluentAssertions;
using NSubstitute;

namespace AutoServiceFlow.Execution.Tests.Application.UseCases.Technicians;

public class CreateTechnicianHandlerTests
{
    private readonly ITechnicianRepository _technicianRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly CreateTechnicianHandler _handler;

    public CreateTechnicianHandlerTests()
    {
        _technicianRepository = Substitute.For<ITechnicianRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _handler = new CreateTechnicianHandler(_technicianRepository, _unitOfWork);
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldCreateTechnician()
    {
        var request = new CreateTechnicianDto("João Silva", "Motor");

        var result = await _handler.Handle(new CreateTechnicianCommand(request), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Name.Should().Be("João Silva");
        result.Value.Specialization.Should().Be("Motor");
        result.Value.Status.Should().Be("Available");

        await _technicianRepository.Received(1).AddAsync(Arg.Any<Technician>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithEmptyName_ShouldThrow()
    {
        var request = new CreateTechnicianDto("", "Motor");

        var act = async () => await _handler.Handle(new CreateTechnicianCommand(request), CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
    }
}
