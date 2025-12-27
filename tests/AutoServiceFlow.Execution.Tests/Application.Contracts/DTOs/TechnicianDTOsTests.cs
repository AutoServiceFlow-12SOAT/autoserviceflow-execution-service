using AutoServiceFlow.Execution.Application.Contracts.Dtos.Technicians;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Application.Contracts.Dtos;

public class TechnicianDtosTests
{
    [Fact]
    public void CreateTechnicianDto_ShouldBeCreatedCorrectly()
    {
        var dto = new CreateTechnicianDto("Roberto Souza", "Engine Specialist");

        dto.Name.Should().Be("Roberto Souza");
        dto.Specialization.Should().Be("Engine Specialist");
    }

    [Fact]
    public void CreateTechnicianDto_WithSameValues_ShouldBeEqual()
    {
        var dto1 = new CreateTechnicianDto("Roberto Souza", "Engine Specialist");
        var dto2 = new CreateTechnicianDto("Roberto Souza", "Engine Specialist");

        dto1.Should().Be(dto2);
    }

    [Fact]
    public void TechnicianResponseDto_ShouldBeCreatedCorrectly()
    {
        var id = Guid.NewGuid();
        var executionId = Guid.NewGuid();
        var workstationId = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;
        var lastActivity = DateTime.UtcNow.AddMinutes(-30);
        
        var dto = new TechnicianResponseDto(
            id, "Roberto Souza", "Engine Specialist", "Available",
            executionId, workstationId, true, createdAt, lastActivity);

        dto.Id.Should().Be(id);
        dto.Name.Should().Be("Roberto Souza");
        dto.Specialization.Should().Be("Engine Specialist");
        dto.Status.Should().Be("Available");
        dto.CurrentExecutionId.Should().Be(executionId);
        dto.CurrentWorkstationId.Should().Be(workstationId);
        dto.IsActive.Should().BeTrue();
        dto.CreatedAt.Should().Be(createdAt);
        dto.LastActivityAt.Should().Be(lastActivity);
    }

    [Fact]
    public void TechnicianListItemDto_ShouldBeCreatedCorrectly()
    {
        var id = Guid.NewGuid();
        var lastActivity = DateTime.UtcNow.AddHours(-1);
        var dto = new TechnicianListItemDto(id, "Roberto Souza", "Engine Specialist", "Available", true, lastActivity);

        dto.Id.Should().Be(id);
        dto.Name.Should().Be("Roberto Souza");
        dto.Specialization.Should().Be("Engine Specialist");
        dto.Status.Should().Be("Available");
        dto.IsActive.Should().BeTrue();
        dto.LastActivityAt.Should().Be(lastActivity);
    }

    [Fact]
    public void TechnicianListResponseDto_ShouldContainItems()
    {
        var items = new List<TechnicianListItemDto>
        {
            new(Guid.NewGuid(), "Roberto Souza", "Engine Specialist", "Available", true, DateTime.UtcNow),
            new(Guid.NewGuid(), "Fernanda Lima", "Electrical Systems", "Busy", true, DateTime.UtcNow)
        };
        var dto = new TechnicianListResponseDto(items, 1, 10, 2, 1);

        dto.Items.Should().HaveCount(2);
        dto.TotalCount.Should().Be(2);
        dto.Page.Should().Be(1);
        dto.PageSize.Should().Be(10);
        dto.TotalPages.Should().Be(1);
    }
}
