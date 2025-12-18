using AutoServiceFlow.Contracts.Events.Executions;
using AutoServiceFlow.Contracts.Events.Orders;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Enums;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Infrastructure.Messaging.Consumers;
using FluentAssertions;
using MassTransit;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace AutoServiceFlow.Execution.Tests.Infrastructure.Messaging;

public class OrderCancelledConsumerTests
{
    private readonly IExecutionRepository _executionRepository;
    private readonly IExecutionQueueService _queueService;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<OrderCancelledConsumer> _logger;
    private readonly OrderCancelledConsumer _consumer;

    public OrderCancelledConsumerTests()
    {
        _executionRepository = Substitute.For<IExecutionRepository>();
        _queueService = Substitute.For<IExecutionQueueService>();
        _publishEndpoint = Substitute.For<IPublishEndpoint>();
        _logger = Substitute.For<ILogger<OrderCancelledConsumer>>();
        _consumer = new OrderCancelledConsumer(_executionRepository, _queueService, _publishEndpoint, _logger);
    }

    [Fact]
    public async Task Consume_WithValidEvent_ShouldCancelExecutionAndPublishEvent()
    {
        var orderId = Guid.NewGuid();
        var execution = ServiceExecution.Create(
            orderId, "OS-123", Guid.NewGuid(), "Cliente Teste", Guid.NewGuid(), "Veículo Teste",
            Guid.NewGuid(), "ORC-123", 3);

        var context = CreateContext(new OrderCancelledEvent
        {
            OrderId = orderId,
            OrderCode = "OS-123",
            Reason = "Cliente desistiu",
            CancelledAt = DateTime.UtcNow,
            CorrelationId = Guid.NewGuid()
        });

        _executionRepository.GetByOrderIdAsync(orderId, Arg.Any<CancellationToken>()).Returns(execution);

        await _consumer.Consume(context);

        execution.Status.Should().Be(ExecutionStatus.Cancelled);
        await _queueService.Received(1).RemoveAsync(execution.Id, Arg.Any<CancellationToken>());
        await _publishEndpoint.Received(1).Publish(Arg.Any<ExecutionCancelledEvent>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Consume_WhenExecutionNotFound_ShouldNotThrow()
    {
        var context = CreateContext(new OrderCancelledEvent
        {
            OrderId = Guid.NewGuid(),
            OrderCode = "OS-999",
            Reason = "Cancelamento",
            CorrelationId = Guid.NewGuid()
        });

        _executionRepository.GetByOrderIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((ServiceExecution?)null);

        var act = async () => await _consumer.Consume(context);

        await act.Should().NotThrowAsync();
        await _queueService.DidNotReceive().RemoveAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
        await _publishEndpoint.DidNotReceive().Publish(Arg.Any<ExecutionCancelledEvent>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Consume_ShouldIncludeReasonInCancelledEvent()
    {
        var orderId = Guid.NewGuid();
        var reason = "Peças indisponíveis no mercado";
        var execution = ServiceExecution.Create(
            orderId, "OS-789", Guid.NewGuid(), "Pedro Alves", Guid.NewGuid(), "Fiat Uno 2019",
            Guid.NewGuid(), "ORC-789", 2);

        var context = CreateContext(new OrderCancelledEvent
        {
            OrderId = orderId,
            OrderCode = "OS-789",
            Reason = reason,
            CancelledAt = DateTime.UtcNow,
            CorrelationId = Guid.NewGuid()
        });

        _executionRepository.GetByOrderIdAsync(orderId, Arg.Any<CancellationToken>()).Returns(execution);

        ExecutionCancelledEvent? capturedEvent = null;
        await _publishEndpoint.Publish(Arg.Do<ExecutionCancelledEvent>(e => capturedEvent = e), Arg.Any<CancellationToken>());

        await _consumer.Consume(context);

        capturedEvent.Should().NotBeNull();
        capturedEvent!.Reason.Should().Be(reason);
    }

    private static ConsumeContext<T> CreateContext<T>(T message) where T : class
    {
        var context = Substitute.For<ConsumeContext<T>>();
        context.Message.Returns(message);
        context.CancellationToken.Returns(CancellationToken.None);
        return context;
    }
}

