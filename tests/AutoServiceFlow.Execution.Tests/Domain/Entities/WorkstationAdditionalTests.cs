using AutoServiceFlow.Execution.Domain.Entities.WorkstationEntities;
using AutoServiceFlow.Execution.Domain.Enums;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Domain.Entities;

public class WorkstationAdditionalTests
{
    [Fact]
    public void Release_WhenNotInUse_ShouldStillWork()
    {
        var workstation = Workstation.Create("Box 01", "Descrição");

        workstation.Release();

        workstation.Status.Should().Be(WorkstationStatus.Available);
    }

    [Fact]
    public void SetMaintenance_WhenMaintenance_ShouldRemain()
    {
        var workstation = Workstation.Create("Box 01", "Descrição");
        workstation.SetMaintenance();

        var act = () => workstation.SetMaintenance();

        act.Should().NotThrow();
    }

    [Fact]
    public void Name_ShouldBeTrimmed()
    {
        var workstation = Workstation.Create("  Box 01  ", "Descrição");

        workstation.Name.Value.Should().Be("Box 01");
    }

    [Fact]
    public void CreatedAt_ShouldBeSetOnCreate()
    {
        var before = DateTime.UtcNow.AddSeconds(-1);

        var workstation = Workstation.Create("Box 01", "Descrição");

        workstation.CreatedAt.Should().BeAfter(before);
    }

    [Fact]
    public void Activate_WhenAlreadyActive_ShouldRemainActive()
    {
        var workstation = Workstation.Create("Box 01", "Descrição");

        workstation.Activate();

        workstation.IsActive.Should().BeTrue();
        workstation.Status.Should().Be(WorkstationStatus.Available);
    }

    [Fact]
    public void Deactivate_WhenInMaintenance_ShouldDeactivate()
    {
        var workstation = Workstation.Create("Box 01", "Descrição");
        workstation.SetMaintenance();

        workstation.Deactivate();

        workstation.IsActive.Should().BeFalse();
    }
}

