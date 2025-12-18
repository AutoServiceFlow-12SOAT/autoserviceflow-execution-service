using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Enums;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Domain.Entities;

public class ServiceExecutionAdditionalTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void Create_WithValidPriorities_ShouldCreate(int priority)
    {
        var execution = ServiceExecution.Create(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", priority);

        execution.Priority.Should().Be(priority);
    }

    [Fact]
    public void SetWaitingParts_WhenInRepair_ShouldSetWaiting()
    {
        var execution = CreateInRepairExecution();

        execution.SetWaitingParts();

        execution.Status.Should().Be(ExecutionStatus.WaitingParts);
    }

    [Fact]
    public void StartRepair_WhenWaitingParts_ShouldStart()
    {
        var execution = CreateInDiagnosisExecution();
        execution.SetWaitingParts();

        execution.StartRepair();

        execution.Status.Should().Be(ExecutionStatus.InRepair);
    }

    [Fact]
    public void Resume_WhenPausedInRepair_ShouldResumeToRepair()
    {
        var execution = CreateInRepairExecution();
        execution.Pause();

        execution.Resume();

        execution.Status.Should().Be(ExecutionStatus.InRepair);
    }

    [Fact]
    public void Pause_WhenInRepair_ShouldPause()
    {
        var execution = CreateInRepairExecution();

        execution.Pause();

        execution.Status.Should().Be(ExecutionStatus.Paused);
    }

    [Fact]
    public void UpdateProgress_WithoutNotes_ShouldUpdateOnlyPercent()
    {
        var execution = CreateInRepairExecution();

        execution.UpdateProgress(80);

        execution.ProgressPercent.Should().Be(80);
        execution.RepairNotes.Should().BeEmpty();
    }

    [Fact]
    public void Code_ShouldStartWithEXE()
    {
        var execution = ServiceExecution.Create(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", 3);

        execution.Code.Value.Should().StartWith("EXE-");
    }

    [Fact]
    public void DiagnosticNotes_InitiallyEmpty()
    {
        var execution = ServiceExecution.Create(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", 3);

        execution.DiagnosticNotes.IsEmpty.Should().BeTrue();
    }

    private static ServiceExecution CreateAssignedExecution()
    {
        var execution = ServiceExecution.Create(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", 3);
        execution.AssignTo(Guid.NewGuid(), "Técnico", Guid.NewGuid(), "Box 01");
        return execution;
    }

    private static ServiceExecution CreateInDiagnosisExecution()
    {
        var execution = CreateAssignedExecution();
        execution.StartDiagnosis();
        return execution;
    }

    private static ServiceExecution CreateInRepairExecution()
    {
        var execution = CreateInDiagnosisExecution();
        execution.StartRepair();
        return execution;
    }
}

