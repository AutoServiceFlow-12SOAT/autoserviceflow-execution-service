using AutoServiceFlow.Execution.Domain.ValueObjects.Executions;
using AutoServiceFlow.Execution.Domain.ValueObjects.Technicians;
using AutoServiceFlow.Execution.Domain.ValueObjects.Workstations;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Domain.ValueObjects;

public class ExecutionCodeTests
{
    [Fact]
    public void Create_WithValidValue_ShouldCreate()
    {
        var code = ExecutionCode.Create("EXE-20251215ABC123");

        code.Should().NotBeNull();
        code.Value.Should().Be("EXE-20251215ABC123");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithInvalidValue_ShouldThrow(string? value)
    {
        var act = () => ExecutionCode.Create(value!);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Generate_ShouldGenerateValidCode()
    {
        var code = ExecutionCode.Generate();

        code.Should().NotBeNull();
        code.Value.Should().StartWith("EXE-");
        code.Value.Length.Should().BeGreaterThan(10);
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        var code = ExecutionCode.Create("EXE-TEST");

        code.ToString().Should().Be("EXE-TEST");
    }

    [Fact]
    public void Equality_SameValue_ShouldBeEqual()
    {
        var code1 = ExecutionCode.Create("EXE-001");
        var code2 = ExecutionCode.Create("EXE-001");

        code1.Should().Be(code2);
    }

    [Fact]
    public void Equality_DifferentValue_ShouldNotBeEqual()
    {
        var code1 = ExecutionCode.Create("EXE-001");
        var code2 = ExecutionCode.Create("EXE-002");

        code1.Should().NotBe(code2);
    }
}

