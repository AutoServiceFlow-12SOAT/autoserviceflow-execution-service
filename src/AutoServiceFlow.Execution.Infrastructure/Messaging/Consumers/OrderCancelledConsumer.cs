using AutoServiceFlow.Contracts.Events.Executions;
using AutoServiceFlow.Contracts.Events.Orders;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace AutoServiceFlow.Execution.Infrastructure.Messaging.Consumers;

public class OrderCancelledConsumer : IConsumer<OrderCancelledEvent>
{
    private readonly IExecutionRepository _executionRepository;
    private readonly IExecutionQueueService _queueService;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<OrderCancelledConsumer> _logger;

    public OrderCancelledConsumer(
        IExecutionRepository executionRepository,
        IExecutionQueueService queueService,
        IPublishEndpoint publishEndpoint,
        ILogger<OrderCancelledConsumer> logger)
    {
        _executionRepository = executionRepository;
        _queueService = queueService;
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderCancelledEvent> context)
    {
        var @event = context.Message;
        _logger.LogInformation("Recebido OrderCancelledEvent para Order {OrderId}", @event.OrderId);

        var execution = await _executionRepository.GetByOrderIdAsync(@event.OrderId);
        if (execution is null)
        {
            _logger.LogWarning("Execução não encontrada para Order {OrderId}", @event.OrderId);
            return;
        }

        execution.Cancel(@event.Reason);
        await _queueService.RemoveAsync(execution.Id);

        await _publishEndpoint.Publish(new ExecutionCancelledEvent
        {
            ExecutionId = execution.Id,
            ExecutionCode = execution.Code.Value,
            OrderId = execution.OrderId,
            OrderCode = @event.OrderCode,
            Reason = @event.Reason,
            CancelledAt = DateTime.UtcNow,
            CorrelationId = @event.CorrelationId
        });

        _logger.LogInformation("Execução {ExecutionId} cancelada para Order {OrderId}", 
            execution.Id, @event.OrderId);
    }
}
