using AutoServiceFlow.Execution.Domain.Entities.WorkstationEntities;
using AutoServiceFlow.Execution.Domain.Enums;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Domain.Entities;

public class WorkstationTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateWorkstation()
    {
        var workstation = Workstation.Create("Box 01", "Elevador hidráulico");

        workstation.Should().NotBeNull();
        workstation.Id.Should().NotBeEmpty();
        workstation.Name.Value.Should().Be("Box 01");
        workstation.Description.Should().Be("Elevador hidráulico");
        workstation.Status.Should().Be(WorkstationStatus.Available);
        workstation.IsActive.Should().BeTrue();
    }

    [Fact]
    public void AssignToExecution_WhenAvailable_ShouldAssign()
    {
        var workstation = Workstation.Create("Box 01", "Descrição");
        var executionId = Guid.NewGuid();
        var technicianId = Guid.NewGuid();

        workstation.AssignToExecution(executionId, technicianId);

        workstation.Status.Should().Be(WorkstationStatus.InUse);
        workstation.CurrentExecutionId.Should().Be(executionId);
        workstation.CurrentTechnicianId.Should().Be(technicianId);
    }

    [Fact]
    public void AssignToExecution_WhenNotAvailable_ShouldThrow()
    {
        var workstation = Workstation.Create("Box 01", "Descrição");
        workstation.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());

        var act = () => workstation.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Release_ShouldRelease()
    {
        var workstation = Workstation.Create("Box 01", "Descrição");
        workstation.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());

        workstation.Release();

        workstation.Status.Should().Be(WorkstationStatus.Available);
        workstation.CurrentExecutionId.Should().BeNull();
        workstation.CurrentTechnicianId.Should().BeNull();
    }

    [Fact]
    public void SetMaintenance_WhenAvailable_ShouldSetMaintenance()
    {
        var workstation = Workstation.Create("Box 01", "Descrição");

        workstation.SetMaintenance();

        workstation.Status.Should().Be(WorkstationStatus.Maintenance);
    }

    [Fact]
    public void SetMaintenance_WhenInUse_ShouldThrow()
    {
        var workstation = Workstation.Create("Box 01", "Descrição");
        workstation.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());

        var act = () => workstation.SetMaintenance();

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void FinishMaintenance_WhenInMaintenance_ShouldFinish()
    {
        var workstation = Workstation.Create("Box 01", "Descrição");
        workstation.SetMaintenance();

        workstation.FinishMaintenance();

        workstation.Status.Should().Be(WorkstationStatus.Available);
    }

    [Fact]
    public void FinishMaintenance_WhenNotInMaintenance_ShouldThrow()
    {
        var workstation = Workstation.Create("Box 01", "Descrição");

        var act = () => workstation.FinishMaintenance();

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Update_ShouldUpdateFields()
    {
        var workstation = Workstation.Create("Box 01", "Descrição");

        workstation.Update("Box 02", "Nova descrição");

        workstation.Name.Value.Should().Be("Box 02");
        workstation.Description.Should().Be("Nova descrição");
    }

    [Fact]
    public void Deactivate_WhenAvailable_ShouldDeactivate()
    {
        var workstation = Workstation.Create("Box 01", "Descrição");

        workstation.Deactivate();

        workstation.IsActive.Should().BeFalse();
        workstation.Status.Should().Be(WorkstationStatus.Inactive);
    }

    [Fact]
    public void Deactivate_WhenInUse_ShouldThrow()
    {
        var workstation = Workstation.Create("Box 01", "Descrição");
        workstation.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());

        var act = () => workstation.Deactivate();

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Activate_ShouldActivate()
    {
        var workstation = Workstation.Create("Box 01", "Descrição");
        workstation.Deactivate();

        workstation.Activate();

        workstation.IsActive.Should().BeTrue();
        workstation.Status.Should().Be(WorkstationStatus.Available);
    }
}

