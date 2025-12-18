using AutoServiceFlow.Execution.Application.Contracts.DTOs.Queue;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Application.Contracts.DTOs;

public class QueueDTOsTests
{
    [Fact]
    public void QueueItemDTO_ShouldBeCreatedCorrectly()
    {
        var executionId = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;
        var dto = new QueueItemDTO(executionId, "EXE-001", "ORD-001", "Carlos Silva", "Honda Civic 2023", 2, 1, createdAt);

        dto.ExecutionId.Should().Be(executionId);
        dto.ExecutionCode.Should().Be("EXE-001");
        dto.OrderCode.Should().Be("ORD-001");
        dto.ClientName.Should().Be("Carlos Silva");
        dto.VehicleDescription.Should().Be("Honda Civic 2023");
        dto.Priority.Should().Be(2);
        dto.Position.Should().Be(1);
        dto.CreatedAt.Should().Be(createdAt);
    }

    [Fact]
    public void QueueItemDTO_WithSameValues_ShouldBeEqual()
    {
        var executionId = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;
        var dto1 = new QueueItemDTO(executionId, "EXE-001", "ORD-001", "Carlos Silva", "Honda Civic 2023", 2, 1, createdAt);
        var dto2 = new QueueItemDTO(executionId, "EXE-001", "ORD-001", "Carlos Silva", "Honda Civic 2023", 2, 1, createdAt);

        dto1.Should().Be(dto2);
    }

    [Fact]
    public void QueueResponseDTO_ShouldBeCreatedCorrectly()
    {
        var items = new List<QueueItemDTO>
        {
            new(Guid.NewGuid(), "EXE-001", "ORD-001", "Carlos Silva", "Honda Civic", 1, 1, DateTime.UtcNow),
            new(Guid.NewGuid(), "EXE-002", "ORD-002", "Maria Santos", "Toyota Corolla", 2, 2, DateTime.UtcNow),
            new(Guid.NewGuid(), "EXE-003", "ORD-003", "Bob Smith", "Ford Focus", 3, 3, DateTime.UtcNow)
        };
        var dto = new QueueResponseDTO(items, 3);

        dto.Items.Should().HaveCount(3);
        dto.TotalCount.Should().Be(3);
    }

    [Fact]
    public void QueueResponseDTO_WithEmptyItems_ShouldHaveZeroCount()
    {
        var items = new List<QueueItemDTO>();
        var dto = new QueueResponseDTO(items, 0);

        dto.Items.Should().BeEmpty();
        dto.TotalCount.Should().Be(0);
    }
}
