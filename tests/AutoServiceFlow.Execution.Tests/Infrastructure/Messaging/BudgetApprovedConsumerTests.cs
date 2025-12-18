using AutoServiceFlow.Contracts.Events.Budgets;
using AutoServiceFlow.Contracts.Events.Executions;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Infrastructure.Messaging.Consumers;
using FluentAssertions;
using MassTransit;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace AutoServiceFlow.Execution.Tests.Infrastructure.Messaging;

public class BudgetApprovedConsumerTests
{
    private readonly IExecutionRepository _executionRepository;
    private readonly IExecutionQueueService _queueService;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<BudgetApprovedConsumer> _logger;
    private readonly BudgetApprovedConsumer _consumer;

    public BudgetApprovedConsumerTests()
    {
        _executionRepository = Substitute.For<IExecutionRepository>();
        _queueService = Substitute.For<IExecutionQueueService>();
        _publishEndpoint = Substitute.For<IPublishEndpoint>();
        _logger = Substitute.For<ILogger<BudgetApprovedConsumer>>();
        _consumer = new BudgetApprovedConsumer(_executionRepository, _queueService, _publishEndpoint, _logger);
    }

    [Fact]
    public async Task Consume_WithValidEvent_ShouldCreateExecutionAndEnqueue()
    {
        var orderId = Guid.NewGuid();
        var context = CreateContext(new BudgetApprovedEvent
        {
            BudgetId = Guid.NewGuid(),
            BudgetCode = "ORC-123",
            OrderId = orderId,
            OrderCode = "OS-123",
            ClientId = Guid.NewGuid(),
            ClientName = "Carlos Ferreira",
            VehicleId = Guid.NewGuid(),
            VehicleDescription = "Honda Civic 2020",
            ApprovedValue = 500m,
            TotalAmount = 500m,
            PaymentId = Guid.NewGuid(),
            PaymentCode = "PAY-123",
            PaymentMethod = "Pix",
            ApprovedAt = DateTime.UtcNow,
            CorrelationId = Guid.NewGuid()
        });

        _executionRepository.GetByOrderIdAsync(orderId, Arg.Any<CancellationToken>()).Returns((ServiceExecution?)null);

        await _consumer.Consume(context);

        await _executionRepository.Received(1).AddAsync(Arg.Any<ServiceExecution>(), Arg.Any<CancellationToken>());
        await _queueService.Received(1).EnqueueAsync(Arg.Any<Guid>(), 3, Arg.Any<CancellationToken>());
        await _publishEndpoint.Received(1).Publish(Arg.Any<ExecutionStartedEvent>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Consume_WhenExecutionAlreadyExists_ShouldNotCreateNew()
    {
        var orderId = Guid.NewGuid();
        var existingExecution = ServiceExecution.Create(
            orderId, "OS-123", Guid.NewGuid(), "Cliente", Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-123", 3);

        var context = CreateContext(new BudgetApprovedEvent
        {
            OrderId = orderId,
            OrderCode = "OS-123",
            CorrelationId = Guid.NewGuid()
        });

        _executionRepository.GetByOrderIdAsync(orderId, Arg.Any<CancellationToken>()).Returns(existingExecution);

        await _consumer.Consume(context);

        await _executionRepository.DidNotReceive().AddAsync(Arg.Any<ServiceExecution>(), Arg.Any<CancellationToken>());
        await _queueService.DidNotReceive().EnqueueAsync(Arg.Any<Guid>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Consume_ShouldPublishExecutionStartedEvent()
    {
        var orderId = Guid.NewGuid();
        var correlationId = Guid.NewGuid();
        var context = CreateContext(new BudgetApprovedEvent
        {
            BudgetId = Guid.NewGuid(),
            BudgetCode = "ORC-456",
            OrderId = orderId,
            OrderCode = "OS-456",
            ClientId = Guid.NewGuid(),
            ClientName = "Ana Silva",
            VehicleId = Guid.NewGuid(),
            VehicleDescription = "Toyota Corolla 2021",
            CorrelationId = correlationId
        });

        _executionRepository.GetByOrderIdAsync(orderId, Arg.Any<CancellationToken>()).Returns((ServiceExecution?)null);

        ExecutionStartedEvent? capturedEvent = null;
        await _publishEndpoint.Publish(Arg.Do<ExecutionStartedEvent>(e => capturedEvent = e), Arg.Any<CancellationToken>());

        await _consumer.Consume(context);

        capturedEvent.Should().NotBeNull();
        capturedEvent!.OrderId.Should().Be(orderId);
        capturedEvent.CorrelationId.Should().Be(correlationId);
    }

    private static ConsumeContext<T> CreateContext<T>(T message) where T : class
    {
        var context = Substitute.For<ConsumeContext<T>>();
        context.Message.Returns(message);
        context.CancellationToken.Returns(CancellationToken.None);
        return context;
    }
}

