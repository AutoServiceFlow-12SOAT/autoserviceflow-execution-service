using AutoServiceFlow.Execution.Domain.Entities.TechnicianEntities;
using AutoServiceFlow.Execution.Domain.Enums;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Domain.Entities;

public class TechnicianTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateTechnician()
    {
        var technician = Technician.Create("João Silva", "Motor");

        technician.Should().NotBeNull();
        technician.Id.Should().NotBeEmpty();
        technician.Name.Value.Should().Be("João Silva");
        technician.Specialization.Should().Be("Motor");
        technician.Status.Should().Be(TechnicianStatus.Available);
        technician.IsActive.Should().BeTrue();
    }

    [Fact]
    public void AssignToExecution_WhenAvailable_ShouldAssign()
    {
        var technician = Technician.Create("João", "Motor");
        var executionId = Guid.NewGuid();
        var workstationId = Guid.NewGuid();

        technician.AssignToExecution(executionId, workstationId);

        technician.Status.Should().Be(TechnicianStatus.Busy);
        technician.CurrentExecutionId.Should().Be(executionId);
        technician.CurrentWorkstationId.Should().Be(workstationId);
    }

    [Fact]
    public void AssignToExecution_WhenNotAvailable_ShouldThrow()
    {
        var technician = Technician.Create("João", "Motor");
        technician.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());

        var act = () => technician.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void ReleaseFromExecution_ShouldRelease()
    {
        var technician = Technician.Create("João", "Motor");
        technician.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());

        technician.ReleaseFromExecution();

        technician.Status.Should().Be(TechnicianStatus.Available);
        technician.CurrentExecutionId.Should().BeNull();
        technician.CurrentWorkstationId.Should().BeNull();
    }

    [Fact]
    public void GoOnBreak_WhenAvailable_ShouldGoOnBreak()
    {
        var technician = Technician.Create("João", "Motor");

        technician.GoOnBreak();

        technician.Status.Should().Be(TechnicianStatus.OnBreak);
    }

    [Fact]
    public void GoOnBreak_WhenBusy_ShouldThrow()
    {
        var technician = Technician.Create("João", "Motor");
        technician.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());

        var act = () => technician.GoOnBreak();

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void GoOnline_ShouldSetAvailable()
    {
        var technician = Technician.Create("João", "Motor");
        technician.GoOnBreak();

        technician.GoOnline();

        technician.Status.Should().Be(TechnicianStatus.Available);
    }

    [Fact]
    public void GoOffline_WhenAvailable_ShouldGoOffline()
    {
        var technician = Technician.Create("João", "Motor");

        technician.GoOffline();

        technician.Status.Should().Be(TechnicianStatus.Offline);
    }

    [Fact]
    public void GoOffline_WhenBusy_ShouldThrow()
    {
        var technician = Technician.Create("João", "Motor");
        technician.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());

        var act = () => technician.GoOffline();

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Update_ShouldUpdateFields()
    {
        var technician = Technician.Create("João", "Motor");

        technician.Update("Carlos", "Elétrica");

        technician.Name.Value.Should().Be("Carlos");
        technician.Specialization.Should().Be("Elétrica");
    }

    [Fact]
    public void Deactivate_WhenAvailable_ShouldDeactivate()
    {
        var technician = Technician.Create("João", "Motor");

        technician.Deactivate();

        technician.IsActive.Should().BeFalse();
        technician.Status.Should().Be(TechnicianStatus.Offline);
    }

    [Fact]
    public void Deactivate_WhenBusy_ShouldThrow()
    {
        var technician = Technician.Create("João", "Motor");
        technician.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());

        var act = () => technician.Deactivate();

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Activate_ShouldActivate()
    {
        var technician = Technician.Create("João", "Motor");
        technician.Deactivate();

        technician.Activate();

        technician.IsActive.Should().BeTrue();
        technician.Status.Should().Be(TechnicianStatus.Available);
    }
}

