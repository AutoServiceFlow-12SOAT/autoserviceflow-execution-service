using AutoServiceFlow.Execution.Application.Contracts.Dtos.Executions;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Application.Contracts.Dtos;

public class UpdateProgressDtoTests
{
    [Fact]
    public void UpdateProgressDto_ShouldBeCreatedWithProgressOnly()
    {
        var dto = new UpdateProgressDto(50);

        dto.ProgressPercent.Should().Be(50);
        dto.RepairNotes.Should().BeNull();
    }

    [Fact]
    public void UpdateProgressDto_ShouldBeCreatedWithProgressAndNotes()
    {
        var dto = new UpdateProgressDto(75, "Engine inspection completed");

        dto.ProgressPercent.Should().Be(75);
        dto.RepairNotes.Should().Be("Engine inspection completed");
    }

    [Fact]
    public void UpdateProgressDto_WithSameValues_ShouldBeEqual()
    {
        var dto1 = new UpdateProgressDto(50, "Notes");
        var dto2 = new UpdateProgressDto(50, "Notes");

        dto1.Should().Be(dto2);
    }

    [Fact]
    public void UpdateProgressDto_With100Percent_ShouldBeValid()
    {
        var dto = new UpdateProgressDto(100, "Service completed");

        dto.ProgressPercent.Should().Be(100);
    }

    [Fact]
    public void UpdateProgressDto_WithZeroPercent_ShouldBeValid()
    {
        var dto = new UpdateProgressDto(0);

        dto.ProgressPercent.Should().Be(0);
    }
}

