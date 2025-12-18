using AutoServiceFlow.Contracts.Events.Executions;
using AutoServiceFlow.Contracts.Events.Payments;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Infrastructure.Messaging.Consumers;
using FluentAssertions;
using MassTransit;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace AutoServiceFlow.Execution.Tests.Infrastructure.Messaging;

public class PaymentConfirmedConsumerTests
{
    private readonly IExecutionRepository _executionRepository;
    private readonly IExecutionQueueService _queueService;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<PaymentConfirmedConsumer> _logger;
    private readonly PaymentConfirmedConsumer _consumer;

    public PaymentConfirmedConsumerTests()
    {
        _executionRepository = Substitute.For<IExecutionRepository>();
        _queueService = Substitute.For<IExecutionQueueService>();
        _publishEndpoint = Substitute.For<IPublishEndpoint>();
        _logger = Substitute.For<ILogger<PaymentConfirmedConsumer>>();
        _consumer = new PaymentConfirmedConsumer(_executionRepository, _queueService, _publishEndpoint, _logger);
    }

    [Fact]
    public async Task Consume_WhenExecutionNotExists_ShouldCreateNewExecution()
    {
        var orderId = Guid.NewGuid();
        var context = CreateContext(new PaymentConfirmedEvent
        {
            PaymentId = Guid.NewGuid(),
            PaymentCode = "PAY-123",
            BudgetId = Guid.NewGuid(),
            BudgetCode = "ORC-123",
            OrderId = orderId,
            OrderCode = "OS-123",
            ClientId = Guid.NewGuid(),
            ClientName = "Ricardo Costa",
            Amount = 750m,
            PaidAt = DateTime.UtcNow,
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

        var context = CreateContext(new PaymentConfirmedEvent
        {
            OrderId = orderId,
            OrderCode = "OS-123",
            CorrelationId = Guid.NewGuid()
        });

        _executionRepository.GetByOrderIdAsync(orderId, Arg.Any<CancellationToken>()).Returns(existingExecution);

        await _consumer.Consume(context);

        await _executionRepository.DidNotReceive().AddAsync(Arg.Any<ServiceExecution>(), Arg.Any<CancellationToken>());
        await _queueService.DidNotReceive().EnqueueAsync(Arg.Any<Guid>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
        await _publishEndpoint.DidNotReceive().Publish(Arg.Any<ExecutionStartedEvent>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Consume_ShouldLogPaymentConfirmation()
    {
        var orderId = Guid.NewGuid();
        var context = CreateContext(new PaymentConfirmedEvent
        {
            PaymentId = Guid.NewGuid(),
            PaymentCode = "PAY-456",
            OrderId = orderId,
            OrderCode = "OS-456",
            Amount = 1200m,
            CorrelationId = Guid.NewGuid()
        });

        _executionRepository.GetByOrderIdAsync(orderId, Arg.Any<CancellationToken>()).Returns((ServiceExecution?)null);

        var act = async () => await _consumer.Consume(context);

        await act.Should().NotThrowAsync();
    }

    private static ConsumeContext<T> CreateContext<T>(T message) where T : class
    {
        var context = Substitute.For<ConsumeContext<T>>();
        context.Message.Returns(message);
        context.CancellationToken.Returns(CancellationToken.None);
        return context;
    }
}

