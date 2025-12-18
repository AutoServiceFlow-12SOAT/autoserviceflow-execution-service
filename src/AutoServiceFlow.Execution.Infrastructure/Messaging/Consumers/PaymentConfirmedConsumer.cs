using AutoServiceFlow.Contracts.Events.Executions;
using AutoServiceFlow.Contracts.Events.Payments;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace AutoServiceFlow.Execution.Infrastructure.Messaging.Consumers;

public class PaymentConfirmedConsumer : IConsumer<PaymentConfirmedEvent>
{
    private readonly IExecutionRepository _executionRepository;
    private readonly IExecutionQueueService _queueService;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<PaymentConfirmedConsumer> _logger;

    public PaymentConfirmedConsumer(
        IExecutionRepository executionRepository,
        IExecutionQueueService queueService,
        IPublishEndpoint publishEndpoint,
        ILogger<PaymentConfirmedConsumer> logger)
    {
        _executionRepository = executionRepository;
        _queueService = queueService;
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PaymentConfirmedEvent> context)
    {
        var @event = context.Message;
        _logger.LogInformation("Recebido PaymentConfirmedEvent para Order {OrderId}", @event.OrderId);

        var execution = await _executionRepository.GetByOrderIdAsync(@event.OrderId);
        if (execution is null)
        {
            _logger.LogInformation("Criando nova execução para Order {OrderId}", @event.OrderId);
            
            execution = ServiceExecution.Create(
                @event.OrderId,
                @event.OrderCode,
                @event.ClientId,
                @event.ClientName,
                Guid.Empty,
                string.Empty,
                @event.BudgetId,
                @event.BudgetCode,
                3);

            await _executionRepository.AddAsync(execution);
            await _queueService.EnqueueAsync(execution.Id, 3);

            await _publishEndpoint.Publish(new ExecutionStartedEvent
            {
                ExecutionId = execution.Id,
                ExecutionCode = execution.Code.Value,
                OrderId = execution.OrderId,
                OrderCode = @event.OrderCode,
                StartedAt = DateTime.UtcNow,
                CorrelationId = @event.CorrelationId
            });
        }

        _logger.LogInformation("Pagamento confirmado processado para Order {OrderId}, Execução {ExecutionId}",
            @event.OrderId, execution.Id);
    }
}
