using AutoServiceFlow.Execution.Application.Contracts.Dtos.Workstations;
using AutoServiceFlow.Execution.Application.UseCases.Workstations.Commands.Create;
using AutoServiceFlow.Execution.Domain.Entities.WorkstationEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;
using FluentAssertions;
using NSubstitute;

namespace AutoServiceFlow.Execution.Tests.Application.UseCases.Workstations;

public class CreateWorkstationHandlerTests
{
    private readonly IWorkstationRepository _workstationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly CreateWorkstationHandler _handler;

    public CreateWorkstationHandlerTests()
    {
        _workstationRepository = Substitute.For<IWorkstationRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _handler = new CreateWorkstationHandler(_workstationRepository, _unitOfWork);
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldCreateWorkstation()
    {
        var request = new CreateWorkstationDto("Box 01", "Elevador hidráulico");

        var result = await _handler.Handle(new CreateWorkstationCommand(request), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Name.Should().Be("Box 01");
        result.Value.Description.Should().Be("Elevador hidráulico");
        result.Value.Status.Should().Be("Available");

        await _workstationRepository.Received(1).AddAsync(Arg.Any<Workstation>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithEmptyName_ShouldThrow()
    {
        var request = new CreateWorkstationDto("", "Descrição");

        var act = async () => await _handler.Handle(new CreateWorkstationCommand(request), CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
    }
}
