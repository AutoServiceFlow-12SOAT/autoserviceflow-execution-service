using AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Application.Contracts.DTOs;

public class UpdateProgressDTOTests
{
    [Fact]
    public void UpdateProgressDTO_ShouldBeCreatedWithProgressOnly()
    {
        var dto = new UpdateProgressDTO(50);

        dto.ProgressPercent.Should().Be(50);
        dto.RepairNotes.Should().BeNull();
    }

    [Fact]
    public void UpdateProgressDTO_ShouldBeCreatedWithProgressAndNotes()
    {
        var dto = new UpdateProgressDTO(75, "Engine inspection completed");

        dto.ProgressPercent.Should().Be(75);
        dto.RepairNotes.Should().Be("Engine inspection completed");
    }

    [Fact]
    public void UpdateProgressDTO_WithSameValues_ShouldBeEqual()
    {
        var dto1 = new UpdateProgressDTO(50, "Notes");
        var dto2 = new UpdateProgressDTO(50, "Notes");

        dto1.Should().Be(dto2);
    }

    [Fact]
    public void UpdateProgressDTO_With100Percent_ShouldBeValid()
    {
        var dto = new UpdateProgressDTO(100, "Service completed");

        dto.ProgressPercent.Should().Be(100);
    }

    [Fact]
    public void UpdateProgressDTO_WithZeroPercent_ShouldBeValid()
    {
        var dto = new UpdateProgressDTO(0);

        dto.ProgressPercent.Should().Be(0);
    }
}

