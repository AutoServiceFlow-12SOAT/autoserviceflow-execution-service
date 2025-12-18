using AutoServiceFlow.Execution.Domain.Entities.TechnicianEntities;
using AutoServiceFlow.Execution.Domain.Enums;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Domain.Entities;

public class TechnicianAdditionalTests
{
    [Fact]
    public void GoOnline_WhenBusy_ShouldRemainBusy()
    {
        var technician = Technician.Create("João", "Motor");
        technician.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());

        technician.GoOnline();

        technician.Status.Should().Be(TechnicianStatus.Busy);
    }

    [Fact]
    public void GoOnline_WhenOffline_ShouldGoAvailable()
    {
        var technician = Technician.Create("João", "Motor");
        technician.GoOffline();

        technician.GoOnline();

        technician.Status.Should().Be(TechnicianStatus.Available);
    }

    [Fact]
    public void LastActivityAt_ShouldUpdateOnAssign()
    {
        var technician = Technician.Create("João", "Motor");
        var initialTime = technician.LastActivityAt;

        technician.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());

        technician.LastActivityAt.Should().NotBeNull();
        technician.LastActivityAt.Should().NotBe(initialTime);
    }

    [Fact]
    public void LastActivityAt_ShouldUpdateOnRelease()
    {
        var technician = Technician.Create("João", "Motor");
        technician.AssignToExecution(Guid.NewGuid(), Guid.NewGuid());
        var afterAssign = technician.LastActivityAt;

        technician.ReleaseFromExecution();

        technician.LastActivityAt.Should().BeOnOrAfter(afterAssign!.Value);
    }

    [Fact]
    public void Name_ShouldBeTrimmed()
    {
        var technician = Technician.Create("  João Silva  ", "Motor");

        technician.Name.Value.Should().Be("João Silva");
    }

    [Fact]
    public void CreatedAt_ShouldBeSetOnCreate()
    {
        var before = DateTime.UtcNow.AddSeconds(-1);

        var technician = Technician.Create("João", "Motor");

        technician.CreatedAt.Should().BeAfter(before);
    }
}

