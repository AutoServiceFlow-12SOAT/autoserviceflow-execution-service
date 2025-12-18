using AutoServiceFlow.Execution.Domain.ValueObjects.Executions;
using AutoServiceFlow.Execution.Domain.ValueObjects.Technicians;
using AutoServiceFlow.Execution.Domain.ValueObjects.Workstations;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Domain.ValueObjects;

public class TechnicianNameTests
{
    [Fact]
    public void Create_WithValidName_ShouldCreate()
    {
        var name = TechnicianName.Create("João Silva");

        name.Should().NotBeNull();
        name.Value.Should().Be("João Silva");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithInvalidName_ShouldThrow(string? value)
    {
        var act = () => TechnicianName.Create(value!);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithNameTooShort_ShouldThrow()
    {
        var act = () => TechnicianName.Create("J");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithNameTooLong_ShouldThrow()
    {
        var longName = new string('a', 101);

        var act = () => TechnicianName.Create(longName);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        var name = TechnicianName.Create("João Silva");

        name.ToString().Should().Be("João Silva");
    }

    [Fact]
    public void Equality_SameValue_ShouldBeEqual()
    {
        var name1 = TechnicianName.Create("João Silva");
        var name2 = TechnicianName.Create("João Silva");

        name1.Should().Be(name2);
    }
}

