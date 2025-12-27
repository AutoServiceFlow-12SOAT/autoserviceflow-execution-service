using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;
using AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Create;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;
using FluentAssertions;
using NSubstitute;

namespace AutoServiceFlow.Execution.Tests.Application.UseCases.Executions;

public class CreateExecutionHandlerTests
{
    private readonly IExecutionRepository _executionRepository;
    private readonly IExecutionQueueService _queueService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly CreateExecutionHandler _handler;

    public CreateExecutionHandlerTests()
    {
        _executionRepository = Substitute.For<IExecutionRepository>();
        _queueService = Substitute.For<IExecutionQueueService>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _handler = new CreateExecutionHandler(_executionRepository, _queueService, _unitOfWork);
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldCreateExecution()
    {
        var request = new CreateExecutionDto(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Cliente Teste",
            Guid.NewGuid(), "Veículo Teste",
            Guid.NewGuid(), "ORC-001", 2);

        _executionRepository.GetByOrderIdAsync(request.OrderId, Arg.Any<CancellationToken>())
            .Returns((ServiceExecution?)null);

        var result = await _handler.Handle(new CreateExecutionCommand(request), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.OrderCode.Should().Be("OS-001");

        await _executionRepository.Received(1).AddAsync(Arg.Any<ServiceExecution>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _queueService.Received(1).EnqueueAsync(Arg.Any<Guid>(), 2, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenOrderAlreadyExists_ShouldReturnFailure()
    {
        var request = new CreateExecutionDto(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", 3);

        var existing = ServiceExecution.Create(
            request.OrderId, "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", 3);

        _executionRepository.GetByOrderIdAsync(request.OrderId, Arg.Any<CancellationToken>())
            .Returns(existing);

        var result = await _handler.Handle(new CreateExecutionCommand(request), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Já existe");
    }
}
