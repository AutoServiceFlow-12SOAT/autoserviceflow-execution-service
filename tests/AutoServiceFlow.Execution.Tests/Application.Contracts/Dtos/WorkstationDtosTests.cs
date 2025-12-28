using AutoServiceFlow.Execution.Application.Contracts.Dtos.Workstations;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Application.Contracts.Dtos;

public class WorkstationDtosTests
{
    [Fact]
    public void CreateWorkstationDto_ShouldBeCreatedCorrectly()
    {
        var dto = new CreateWorkstationDto("Bay 1", "Main service bay with lift");

        dto.Name.Should().Be("Bay 1");
        dto.Description.Should().Be("Main service bay with lift");
    }

    [Fact]
    public void CreateWorkstationDto_WithSameValues_ShouldBeEqual()
    {
        var dto1 = new CreateWorkstationDto("Bay 1", "Main service bay with lift");
        var dto2 = new CreateWorkstationDto("Bay 1", "Main service bay with lift");

        dto1.Should().Be(dto2);
    }

    [Fact]
    public void WorkstationResponseDto_ShouldBeCreatedCorrectly()
    {
        var id = Guid.NewGuid();
        var executionId = Guid.NewGuid();
        var technicianId = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;
        
        var dto = new WorkstationResponseDto(
            id, "Bay 1", "Main service bay with lift", "Available",
            executionId, technicianId, true, createdAt);

        dto.Id.Should().Be(id);
        dto.Name.Should().Be("Bay 1");
        dto.Description.Should().Be("Main service bay with lift");
        dto.Status.Should().Be("Available");
        dto.CurrentExecutionId.Should().Be(executionId);
        dto.CurrentTechnicianId.Should().Be(technicianId);
        dto.IsActive.Should().BeTrue();
        dto.CreatedAt.Should().Be(createdAt);
    }

    [Fact]
    public void WorkstationListItemDto_ShouldBeCreatedCorrectly()
    {
        var id = Guid.NewGuid();
        var dto = new WorkstationListItemDto(id, "Bay 1", "Main service bay with lift", "Available", true);

        dto.Id.Should().Be(id);
        dto.Name.Should().Be("Bay 1");
        dto.Description.Should().Be("Main service bay with lift");
        dto.Status.Should().Be("Available");
        dto.IsActive.Should().BeTrue();
    }

    [Fact]
    public void WorkstationListResponseDto_ShouldContainItems()
    {
        var items = new List<WorkstationListItemDto>
        {
            new(Guid.NewGuid(), "Bay 1", "Main service bay with lift", "Available", true),
            new(Guid.NewGuid(), "Bay 2", "Secondary service bay", "InUse", true)
        };
        var dto = new WorkstationListResponseDto(items, 1, 10, 2, 1);

        dto.Items.Should().HaveCount(2);
        dto.TotalCount.Should().Be(2);
        dto.Page.Should().Be(1);
        dto.PageSize.Should().Be(10);
        dto.TotalPages.Should().Be(1);
    }
}
