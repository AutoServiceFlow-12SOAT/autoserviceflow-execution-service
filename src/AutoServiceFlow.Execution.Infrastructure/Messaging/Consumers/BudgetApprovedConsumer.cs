using AutoServiceFlow.Contracts.Events.Budgets;
using AutoServiceFlow.Contracts.Events.Executions;
using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace AutoServiceFlow.Execution.Infrastructure.Messaging.Consumers;

public class BudgetApprovedConsumer : IConsumer<BudgetApprovedEvent>
{
    private readonly IExecutionRepository _executionRepository;
    private readonly IExecutionQueueService _queueService;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<BudgetApprovedConsumer> _logger;

    public BudgetApprovedConsumer(
        IExecutionRepository executionRepository,
        IExecutionQueueService queueService,
        IPublishEndpoint publishEndpoint,
        ILogger<BudgetApprovedConsumer> logger)
    {
        _executionRepository = executionRepository;
        _queueService = queueService;
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<BudgetApprovedEvent> context)
    {
        var @event = context.Message;
        _logger.LogInformation("Recebido BudgetApprovedEvent para Order {OrderId}", @event.OrderId);

        var existingExecution = await _executionRepository.GetByOrderIdAsync(@event.OrderId);
        if (existingExecution is not null)
        {
            _logger.LogWarning("Execução já existe para Order {OrderId}", @event.OrderId);
            return;
        }

        var execution = ServiceExecution.Create(
            @event.OrderId,
            @event.OrderCode,
            @event.ClientId,
            @event.ClientName,
            @event.VehicleId,
            @event.VehicleDescription,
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

        _logger.LogInformation("Execução {ExecutionId} criada e adicionada à fila para Order {OrderId}", 
            execution.Id, @event.OrderId);
    }
}
