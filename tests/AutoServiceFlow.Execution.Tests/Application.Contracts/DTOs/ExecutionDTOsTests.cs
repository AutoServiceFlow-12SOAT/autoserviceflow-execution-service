using AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Application.Contracts.Dtos;

public class ExecutionDtosTests
{
    [Fact]
    public void CreateExecutionDto_ShouldBeCreatedCorrectly()
    {
        var orderId = Guid.NewGuid();
        var clientId = Guid.NewGuid();
        var vehicleId = Guid.NewGuid();
        var budgetId = Guid.NewGuid();
        var dto = new CreateExecutionDto(orderId, "ORD-001", clientId, "Carlos Silva", vehicleId, "Honda Civic 2023", budgetId, "BUD-001", 2);

        dto.OrderId.Should().Be(orderId);
        dto.OrderCode.Should().Be("ORD-001");
        dto.ClientId.Should().Be(clientId);
        dto.ClientName.Should().Be("Carlos Silva");
        dto.VehicleId.Should().Be(vehicleId);
        dto.VehicleDescription.Should().Be("Honda Civic 2023");
        dto.BudgetId.Should().Be(budgetId);
        dto.BudgetCode.Should().Be("BUD-001");
        dto.Priority.Should().Be(2);
    }

    [Fact]
    public void CreateExecutionDto_WithDefaultPriority_ShouldBe3()
    {
        var orderId = Guid.NewGuid();
        var clientId = Guid.NewGuid();
        var vehicleId = Guid.NewGuid();
        var budgetId = Guid.NewGuid();
        var dto = new CreateExecutionDto(orderId, "ORD-001", clientId, "Carlos Silva", vehicleId, "Honda Civic 2023", budgetId, "BUD-001");

        dto.Priority.Should().Be(3);
    }

    [Fact]
    public void CreateExecutionDto_WithSameValues_ShouldBeEqual()
    {
        var orderId = Guid.NewGuid();
        var clientId = Guid.NewGuid();
        var vehicleId = Guid.NewGuid();
        var budgetId = Guid.NewGuid();
        var dto1 = new CreateExecutionDto(orderId, "ORD-001", clientId, "Carlos Silva", vehicleId, "Honda Civic 2023", budgetId, "BUD-001", 2);
        var dto2 = new CreateExecutionDto(orderId, "ORD-001", clientId, "Carlos Silva", vehicleId, "Honda Civic 2023", budgetId, "BUD-001", 2);

        dto1.Should().Be(dto2);
    }

    [Fact]
    public void AssignExecutionDto_ShouldBeCreatedCorrectly()
    {
        var technicianId = Guid.NewGuid();
        var workstationId = Guid.NewGuid();
        var dto = new AssignExecutionDto(technicianId, workstationId);

        dto.TechnicianId.Should().Be(technicianId);
        dto.WorkstationId.Should().Be(workstationId);
    }

    [Fact]
    public void CompleteExecutionDto_ShouldBeCreatedCorrectly()
    {
        var dto = new CompleteExecutionDto("All services completed successfully");

        dto.FinalNotes.Should().Be("All services completed successfully");
    }

    [Fact]
    public void CompleteExecutionDto_WithDefaultNotes_ShouldBeNull()
    {
        var dto = new CompleteExecutionDto();

        dto.FinalNotes.Should().BeNull();
    }

    [Fact]
    public void FailExecutionDto_ShouldBeCreatedCorrectly()
    {
        var dto = new FailExecutionDto("Parts unavailable");

        dto.Reason.Should().Be("Parts unavailable");
    }

    [Fact]
    public void ExecutionListItemDto_ShouldBeCreatedCorrectly()
    {
        var id = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;
        var dto = new ExecutionListItemDto(
            id, "EXE-001", "ORD-001", "Carlos Silva", "Honda Civic 2023",
            "Tech Name", "Workstation 1", "InProgress", 2, 50, createdAt, null);

        dto.Id.Should().Be(id);
        dto.Code.Should().Be("EXE-001");
        dto.OrderCode.Should().Be("ORD-001");
        dto.ClientName.Should().Be("Carlos Silva");
        dto.VehicleDescription.Should().Be("Honda Civic 2023");
        dto.TechnicianName.Should().Be("Tech Name");
        dto.WorkstationName.Should().Be("Workstation 1");
        dto.Status.Should().Be("InProgress");
        dto.Priority.Should().Be(2);
        dto.ProgressPercent.Should().Be(50);
        dto.CreatedAt.Should().Be(createdAt);
    }

    [Fact]
    public void ExecutionListResponseDto_ShouldContainItems()
    {
        var items = new List<ExecutionListItemDto>
        {
            new(Guid.NewGuid(), "EXE-001", "ORD-001", "Carlos Silva", "Honda Civic 2023", null, null, "InProgress", 2, 50, DateTime.UtcNow, null),
            new(Guid.NewGuid(), "EXE-002", "ORD-002", "Maria Santos", "Toyota Corolla 2022", null, null, "Completed", 3, 100, DateTime.UtcNow, null)
        };
        var dto = new ExecutionListResponseDto(items, 1, 10, 2, 1);

        dto.Items.Should().HaveCount(2);
        dto.TotalCount.Should().Be(2);
        dto.Page.Should().Be(1);
        dto.PageSize.Should().Be(10);
        dto.TotalPages.Should().Be(1);
    }
}
