namespace AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;

public record CreateExecutionDTO(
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

