namespace AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;

public record CreateExecutionDto(
    Guid OrderId,
    string OrderCode,
    Guid ClientId,
    string ClientName,
    Guid VehicleId,
    string VehicleDescription,
    Guid BudgetId,
    string BudgetCode,
    int Priority = 3
);

