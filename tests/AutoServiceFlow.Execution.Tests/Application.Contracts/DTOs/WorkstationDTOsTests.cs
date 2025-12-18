using AutoServiceFlow.Execution.Application.Contracts.DTOs.Workstations;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Application.Contracts.DTOs;

public class WorkstationDTOsTests
{
    [Fact]
    public void CreateWorkstationDTO_ShouldBeCreatedCorrectly()
    {
        var dto = new CreateWorkstationDTO("Bay 1", "Main service bay with lift");

        dto.Name.Should().Be("Bay 1");
        dto.Description.Should().Be("Main service bay with lift");
    }

    [Fact]
    public void CreateWorkstationDTO_WithSameValues_ShouldBeEqual()
    {
        var dto1 = new CreateWorkstationDTO("Bay 1", "Main service bay with lift");
        var dto2 = new CreateWorkstationDTO("Bay 1", "Main service bay with lift");

        dto1.Should().Be(dto2);
    }

    [Fact]
    public void WorkstationResponseDTO_ShouldBeCreatedCorrectly()
    {
        var id = Guid.NewGuid();
        var executionId = Guid.NewGuid();
        var technicianId = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;
        
        var dto = new WorkstationResponseDTO(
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
    public void WorkstationListItemDTO_ShouldBeCreatedCorrectly()
    {
        var id = Guid.NewGuid();
        var dto = new WorkstationListItemDTO(id, "Bay 1", "Main service bay with lift", "Available", true);

        dto.Id.Should().Be(id);
        dto.Name.Should().Be("Bay 1");
        dto.Description.Should().Be("Main service bay with lift");
        dto.Status.Should().Be("Available");
        dto.IsActive.Should().BeTrue();
    }

    [Fact]
    public void WorkstationListResponseDTO_ShouldContainItems()
    {
        var items = new List<WorkstationListItemDTO>
        {
            new(Guid.NewGuid(), "Bay 1", "Main service bay with lift", "Available", true),
            new(Guid.NewGuid(), "Bay 2", "Secondary service bay", "InUse", true)
        };
        var dto = new WorkstationListResponseDTO(items, 1, 10, 2, 1);

        dto.Items.Should().HaveCount(2);
        dto.TotalCount.Should().Be(2);
        dto.Page.Should().Be(1);
        dto.PageSize.Should().Be(10);
        dto.TotalPages.Should().Be(1);
    }
}
