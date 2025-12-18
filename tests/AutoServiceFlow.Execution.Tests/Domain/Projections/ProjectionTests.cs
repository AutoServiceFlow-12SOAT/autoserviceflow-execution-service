using AutoServiceFlow.Execution.Domain.Enums;
using AutoServiceFlow.Execution.Domain.Projections.ExecutionProjections;
using AutoServiceFlow.Execution.Domain.Projections.TechnicianProjections;
using AutoServiceFlow.Execution.Domain.Projections.WorkstationProjections;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Domain.Projections;

public class ProjectionTests
{
    [Fact]
    public void ExecutionListItemSnapshot_ShouldBeCreatedCorrectly()
    {
        var id = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;
        var estimatedAt = DateTime.UtcNow.AddHours(2);

        var snapshot = new ExecutionListItemSnapshot(
            id, "EXE-001", "ORD-001", "Carlos Silva", "Honda Civic 2023",
            "Tech Smith", "Workstation A", ExecutionStatus.InRepair,
            1, 50, createdAt, estimatedAt
        );

        snapshot.Id.Should().Be(id);
        snapshot.Code.Should().Be("EXE-001");
        snapshot.OrderCode.Should().Be("ORD-001");
        snapshot.ClientName.Should().Be("Carlos Silva");
        snapshot.VehicleDescription.Should().Be("Honda Civic 2023");
        snapshot.TechnicianName.Should().Be("Tech Smith");
        snapshot.WorkstationName.Should().Be("Workstation A");
        snapshot.Status.Should().Be(ExecutionStatus.InRepair);
        snapshot.Priority.Should().Be(1);
        snapshot.ProgressPercent.Should().Be(50);
        snapshot.CreatedAt.Should().Be(createdAt);
        snapshot.EstimatedCompletionAt.Should().Be(estimatedAt);
    }

    [Fact]
    public void ExecutionListItemSnapshot_WithNullOptionalFields_ShouldBeValid()
    {
        var snapshot = new ExecutionListItemSnapshot(
            Guid.NewGuid(), "EXE-001", "ORD-001", "Client", "Vehicle",
            null, null, ExecutionStatus.InQueue,
            1, 0, DateTime.UtcNow, null
        );

        snapshot.TechnicianName.Should().BeNull();
        snapshot.WorkstationName.Should().BeNull();
        snapshot.EstimatedCompletionAt.Should().BeNull();
    }

    [Fact]
    public void QueueItemSnapshot_ShouldBeCreatedCorrectly()
    {
        var id = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;

        var snapshot = new QueueItemSnapshot(
            id, "EXE-001", "ORD-001", "Client Name", "Vehicle Desc",
            1, 5, createdAt
        );

        snapshot.ExecutionId.Should().Be(id);
        snapshot.ExecutionCode.Should().Be("EXE-001");
        snapshot.OrderCode.Should().Be("ORD-001");
        snapshot.ClientName.Should().Be("Client Name");
        snapshot.VehicleDescription.Should().Be("Vehicle Desc");
        snapshot.Priority.Should().Be(1);
        snapshot.Position.Should().Be(5);
        snapshot.CreatedAt.Should().Be(createdAt);
    }

    [Fact]
    public void TechnicianListItemSnapshot_ShouldBeCreatedCorrectly()
    {
        var id = Guid.NewGuid();
        var lastActivity = DateTime.UtcNow;

        var snapshot = new TechnicianListItemSnapshot(
            id, "Ricardo Mendes", "Mechanic", TechnicianStatus.Available, true, lastActivity
        );

        snapshot.Id.Should().Be(id);
        snapshot.Name.Should().Be("Ricardo Mendes");
        snapshot.Specialization.Should().Be("Mechanic");
        snapshot.Status.Should().Be(TechnicianStatus.Available);
        snapshot.IsActive.Should().BeTrue();
        snapshot.LastActivityAt.Should().Be(lastActivity);
    }

    [Fact]
    public void TechnicianListItemSnapshot_WithNullLastActivity_ShouldBeValid()
    {
        var snapshot = new TechnicianListItemSnapshot(
            Guid.NewGuid(), "Tech", "Spec", TechnicianStatus.Busy, true, null
        );

        snapshot.LastActivityAt.Should().BeNull();
    }

    [Fact]
    public void WorkstationListItemSnapshot_ShouldBeCreatedCorrectly()
    {
        var id = Guid.NewGuid();

        var snapshot = new WorkstationListItemSnapshot(
            id, "Workstation A", "Main bay", WorkstationStatus.Available, true
        );

        snapshot.Id.Should().Be(id);
        snapshot.Name.Should().Be("Workstation A");
        snapshot.Description.Should().Be("Main bay");
        snapshot.Status.Should().Be(WorkstationStatus.Available);
        snapshot.IsActive.Should().BeTrue();
    }

    [Fact]
    public void TwoSnapshots_WithSameValues_ShouldBeEqual()
    {
        var id = Guid.NewGuid();
        var lastActivity = DateTime.UtcNow;

        var snapshot1 = new TechnicianListItemSnapshot(id, "Name", "Spec", TechnicianStatus.Available, true, lastActivity);
        var snapshot2 = new TechnicianListItemSnapshot(id, "Name", "Spec", TechnicianStatus.Available, true, lastActivity);

        snapshot1.Should().Be(snapshot2);
    }

    [Fact]
    public void WorkstationSnapshots_WithSameValues_ShouldBeEqual()
    {
        var id = Guid.NewGuid();

        var snapshot1 = new WorkstationListItemSnapshot(id, "WS1", "Desc", WorkstationStatus.InUse, false);
        var snapshot2 = new WorkstationListItemSnapshot(id, "WS1", "Desc", WorkstationStatus.InUse, false);

        snapshot1.Should().Be(snapshot2);
    }
}
