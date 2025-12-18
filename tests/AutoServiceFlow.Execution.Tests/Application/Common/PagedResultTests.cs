using AutoServiceFlow.Execution.Application.Common;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Application.Common;

public class PagedResultTests
{
    [Fact]
    public void PagedResult_ShouldSetPropertiesCorrectly()
    {
        var items = new List<string> { "Item1", "Item2", "Item3" };

        var result = new PagedResult<string>(items, 1, 10, 100);

        result.Items.Should().BeEquivalentTo(items);
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(10);
        result.TotalCount.Should().Be(100);
    }

    [Fact]
    public void TotalPages_ShouldCalculateCorrectly_WhenExactDivision()
    {
        var items = new List<int> { 1, 2, 3 };

        var result = new PagedResult<int>(items, 1, 10, 100);

        result.TotalPages.Should().Be(10);
    }

    [Fact]
    public void TotalPages_ShouldRoundUp_WhenNotExactDivision()
    {
        var items = new List<int> { 1, 2, 3 };

        var result = new PagedResult<int>(items, 1, 10, 95);

        result.TotalPages.Should().Be(10);
    }

    [Fact]
    public void TotalPages_ShouldBeOne_WhenTotalCountLessThanPageSize()
    {
        var items = new List<int> { 1, 2, 3 };

        var result = new PagedResult<int>(items, 1, 10, 5);

        result.TotalPages.Should().Be(1);
    }

    [Fact]
    public void TotalPages_ShouldBeZero_WhenTotalCountIsZero()
    {
        var items = new List<int>();

        var result = new PagedResult<int>(items, 1, 10, 0);

        result.TotalPages.Should().Be(0);
    }

    [Fact]
    public void PagedResult_ShouldWorkWithComplexTypes()
    {
        var items = new List<TestItem>
        {
            new TestItem(1, "First"),
            new TestItem(2, "Second")
        };

        var result = new PagedResult<TestItem>(items, 2, 5, 50);

        result.Items.Should().HaveCount(2);
        result.Page.Should().Be(2);
        result.PageSize.Should().Be(5);
        result.TotalCount.Should().Be(50);
        result.TotalPages.Should().Be(10);
    }

    private record TestItem(int Id, string Name);
}

