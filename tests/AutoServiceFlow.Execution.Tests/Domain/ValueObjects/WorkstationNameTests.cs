using AutoServiceFlow.Execution.Domain.ValueObjects.Executions;
using AutoServiceFlow.Execution.Domain.ValueObjects.Technicians;
using AutoServiceFlow.Execution.Domain.ValueObjects.Workstations;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Domain.ValueObjects;

public class WorkstationNameTests
{
    [Fact]
    public void Create_WithValidName_ShouldCreate()
    {
        var name = WorkstationName.Create("Box 01");

        name.Should().NotBeNull();
        name.Value.Should().Be("Box 01");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithInvalidName_ShouldThrow(string? value)
    {
        var act = () => WorkstationName.Create(value!);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithNameTooShort_ShouldThrow()
    {
        var act = () => WorkstationName.Create("A");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithNameTooLong_ShouldThrow()
    {
        var longName = new string('a', 51);

        var act = () => WorkstationName.Create(longName);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        var name = WorkstationName.Create("Box 01");

        name.ToString().Should().Be("Box 01");
    }

    [Fact]
    public void Equality_SameValue_ShouldBeEqual()
    {
        var name1 = WorkstationName.Create("Box 01");
        var name2 = WorkstationName.Create("Box 01");

        name1.Should().Be(name2);
    }
}

