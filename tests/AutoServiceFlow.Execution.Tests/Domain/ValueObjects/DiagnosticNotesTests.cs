using AutoServiceFlow.Execution.Domain.ValueObjects.Executions;
using AutoServiceFlow.Execution.Domain.ValueObjects.Technicians;
using AutoServiceFlow.Execution.Domain.ValueObjects.Workstations;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Domain.ValueObjects;

public class DiagnosticNotesTests
{
    [Fact]
    public void Create_WithValidNotes_ShouldCreate()
    {
        var notes = DiagnosticNotes.Create("Problema no motor");

        notes.Should().NotBeNull();
        notes.Value.Should().Be("Problema no motor");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithInvalidNotes_ShouldThrow(string? value)
    {
        var act = () => DiagnosticNotes.Create(value!);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Empty_ShouldCreateEmptyNotes()
    {
        var notes = DiagnosticNotes.Empty();

        notes.Should().NotBeNull();
        notes.Value.Should().BeEmpty();
        notes.IsEmpty.Should().BeTrue();
    }

    [Fact]
    public void IsEmpty_WhenCreated_ShouldBeFalse()
    {
        var notes = DiagnosticNotes.Create("Notas");

        notes.IsEmpty.Should().BeFalse();
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        var notes = DiagnosticNotes.Create("Problema identificado");

        notes.ToString().Should().Be("Problema identificado");
    }

    [Fact]
    public void Equality_SameValue_ShouldBeEqual()
    {
        var notes1 = DiagnosticNotes.Create("Notas");
        var notes2 = DiagnosticNotes.Create("Notas");

        notes1.Should().Be(notes2);
    }
}

