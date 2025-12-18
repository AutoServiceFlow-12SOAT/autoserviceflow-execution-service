using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Enums;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Domain.Entities;

public class ServiceExecutionTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateExecution()
    {
        var orderId = Guid.NewGuid();
        var clientId = Guid.NewGuid();
        var vehicleId = Guid.NewGuid();
        var budgetId = Guid.NewGuid();

        var execution = ServiceExecution.Create(
            orderId, "OS-001",
            clientId, "Cliente Teste",
            vehicleId, "Veículo Teste",
            budgetId, "ORC-001", 2);

        execution.Should().NotBeNull();
        execution.Id.Should().NotBeEmpty();
        execution.Code.Should().NotBeNull();
        execution.OrderId.Should().Be(orderId);
        execution.ClientId.Should().Be(clientId);
        execution.VehicleId.Should().Be(vehicleId);
        execution.BudgetId.Should().Be(budgetId);
        execution.Status.Should().Be(ExecutionStatus.InQueue);
        execution.Priority.Should().Be(2);
        execution.ProgressPercent.Should().Be(0);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(-1)]
    public void Create_WithInvalidPriority_ShouldThrow(int priority)
    {
        var act = () => ServiceExecution.Create(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", priority);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*Prioridade*");
    }

    [Fact]
    public void AssignTo_WhenInQueue_ShouldAssign()
    {
        var execution = CreateExecution();
        var technicianId = Guid.NewGuid();
        var workstationId = Guid.NewGuid();

        execution.AssignTo(technicianId, "Técnico", workstationId, "Box 01");

        execution.Status.Should().Be(ExecutionStatus.Assigned);
        execution.TechnicianId.Should().Be(technicianId);
        execution.WorkstationId.Should().Be(workstationId);
        execution.AssignedAt.Should().NotBeNull();
    }

    [Fact]
    public void AssignTo_WhenNotInQueue_ShouldThrow()
    {
        var execution = CreateAssignedExecution();

        var act = () => execution.AssignTo(Guid.NewGuid(), "Técnico", Guid.NewGuid(), "Box");

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void StartDiagnosis_WhenAssigned_ShouldStart()
    {
        var execution = CreateAssignedExecution();

        execution.StartDiagnosis();

        execution.Status.Should().Be(ExecutionStatus.InDiagnosis);
        execution.StartedAt.Should().NotBeNull();
        execution.ProgressPercent.Should().Be(10);
    }

    [Fact]
    public void StartDiagnosis_WhenNotAssigned_ShouldThrow()
    {
        var execution = CreateExecution();

        var act = () => execution.StartDiagnosis();

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void CompleteDiagnosis_WhenInDiagnosis_ShouldComplete()
    {
        var execution = CreateInDiagnosisExecution();

        execution.CompleteDiagnosis("Problema identificado");

        execution.DiagnosticNotes.Value.Should().Be("Problema identificado");
        execution.ProgressPercent.Should().Be(30);
    }

    [Fact]
    public void SetWaitingParts_WhenInDiagnosis_ShouldSetWaiting()
    {
        var execution = CreateInDiagnosisExecution();

        execution.SetWaitingParts();

        execution.Status.Should().Be(ExecutionStatus.WaitingParts);
    }

    [Fact]
    public void StartRepair_WhenInDiagnosis_ShouldStart()
    {
        var execution = CreateInDiagnosisExecution();

        execution.StartRepair();

        execution.Status.Should().Be(ExecutionStatus.InRepair);
        execution.ProgressPercent.Should().Be(50);
    }

    [Fact]
    public void UpdateProgress_WhenInRepair_ShouldUpdate()
    {
        var execution = CreateInRepairExecution();

        execution.UpdateProgress(75, "Reparando motor");

        execution.ProgressPercent.Should().Be(75);
        execution.RepairNotes.Should().Be("Reparando motor");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void UpdateProgress_WithInvalidPercent_ShouldThrow(int percent)
    {
        var execution = CreateInRepairExecution();

        var act = () => execution.UpdateProgress(percent);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Complete_WhenInRepair_ShouldComplete()
    {
        var execution = CreateInRepairExecution();

        execution.Complete("Serviço finalizado");

        execution.Status.Should().Be(ExecutionStatus.Completed);
        execution.ProgressPercent.Should().Be(100);
        execution.CompletedAt.Should().NotBeNull();
    }

    [Fact]
    public void Fail_ShouldSetFailedStatus()
    {
        var execution = CreateInRepairExecution();

        execution.Fail("Peça não disponível");

        execution.Status.Should().Be(ExecutionStatus.Failed);
        execution.FailureReason.Should().Be("Peça não disponível");
    }

    [Fact]
    public void Fail_WithEmptyReason_ShouldThrow()
    {
        var execution = CreateInRepairExecution();

        var act = () => execution.Fail("");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Pause_WhenInDiagnosis_ShouldPause()
    {
        var execution = CreateInDiagnosisExecution();

        execution.Pause();

        execution.Status.Should().Be(ExecutionStatus.Paused);
    }

    [Fact]
    public void Resume_WhenPaused_ShouldResume()
    {
        var execution = CreateInDiagnosisExecution();
        execution.Pause();

        execution.Resume();

        execution.Status.Should().Be(ExecutionStatus.InDiagnosis);
    }

    [Fact]
    public void SetEstimatedCompletion_WithFutureDate_ShouldSet()
    {
        var execution = CreateExecution();
        var futureDate = DateTime.UtcNow.AddHours(2);

        execution.SetEstimatedCompletion(futureDate);

        execution.EstimatedCompletionAt.Should().Be(futureDate);
    }

    [Fact]
    public void SetEstimatedCompletion_WithPastDate_ShouldThrow()
    {
        var execution = CreateExecution();

        var act = () => execution.SetEstimatedCompletion(DateTime.UtcNow.AddHours(-1));

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void UpdatePriority_WithValidValue_ShouldUpdate()
    {
        var execution = CreateExecution();

        execution.UpdatePriority(1);

        execution.Priority.Should().Be(1);
    }

    private static ServiceExecution CreateExecution()
    {
        return ServiceExecution.Create(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", 3);
    }

    private static ServiceExecution CreateAssignedExecution()
    {
        var execution = CreateExecution();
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

