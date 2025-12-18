using AutoServiceFlow.Execution.Domain.Enums;
using AutoServiceFlow.Execution.Domain.ValueObjects.Executions;

namespace AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;

public class ServiceExecution
{
    public Guid Id { get; private set; }
    public ExecutionCode Code { get; private set; } = null!;
    
    public Guid OrderId { get; private set; }
    public string OrderCode { get; private set; } = string.Empty;
    public Guid ClientId { get; private set; }
    public string ClientName { get; private set; } = string.Empty;
    public Guid VehicleId { get; private set; }
    public string VehicleDescription { get; private set; } = string.Empty;
    
    public Guid BudgetId { get; private set; }
    public string BudgetCode { get; private set; } = string.Empty;
    
    public Guid? TechnicianId { get; private set; }
    public string? TechnicianName { get; private set; }
    public Guid? WorkstationId { get; private set; }
    public string? WorkstationName { get; private set; }
    
    public ExecutionStatus Status { get; private set; }
    public int Priority { get; private set; }
    public int ProgressPercent { get; private set; }
    
    public DiagnosticNotes DiagnosticNotes { get; private set; } = DiagnosticNotes.Empty();
    public string RepairNotes { get; private set; } = string.Empty;
    public string FailureReason { get; private set; } = string.Empty;
    
    public DateTime CreatedAt { get; private set; }
    public DateTime? AssignedAt { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public DateTime? EstimatedCompletionAt { get; private set; }

    private ServiceExecution() { }

    public static ServiceExecution Create(
        Guid orderId,
        string orderCode,
        Guid clientId,
        string clientName,
        Guid vehicleId,
        string vehicleDescription,
        Guid budgetId,
        string budgetCode,
        int priority = 3)
    {
        if (priority < 1 || priority > 5)
            throw new ArgumentException("Prioridade deve estar entre 1 e 5.", nameof(priority));

        return new ServiceExecution
        {
            Id = Guid.NewGuid(),
            Code = ExecutionCode.Generate(),
            OrderId = orderId,
            OrderCode = orderCode,
            ClientId = clientId,
            ClientName = clientName,
            VehicleId = vehicleId,
            VehicleDescription = vehicleDescription,
            BudgetId = budgetId,
            BudgetCode = budgetCode,
            Status = ExecutionStatus.InQueue,
            Priority = priority,
            ProgressPercent = 0,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void AssignTo(Guid technicianId, string technicianName, Guid workstationId, string workstationName)
    {
        if (Status != ExecutionStatus.InQueue)
            throw new InvalidOperationException("Execução só pode ser atribuída quando está na fila.");

        TechnicianId = technicianId;
        TechnicianName = technicianName;
        WorkstationId = workstationId;
        WorkstationName = workstationName;
        Status = ExecutionStatus.Assigned;
        AssignedAt = DateTime.UtcNow;
    }

    public void StartDiagnosis()
    {
        if (Status != ExecutionStatus.Assigned)
            throw new InvalidOperationException("Execução deve estar atribuída para iniciar diagnóstico.");

        Status = ExecutionStatus.InDiagnosis;
        StartedAt = DateTime.UtcNow;
        ProgressPercent = 10;
    }

    public void CompleteDiagnosis(string diagnosticNotes)
    {
        if (Status != ExecutionStatus.InDiagnosis)
            throw new InvalidOperationException("Execução deve estar em diagnóstico.");

        DiagnosticNotes = DiagnosticNotes.Create(diagnosticNotes);
        ProgressPercent = 30;
    }

    public void SetWaitingParts()
    {
        if (Status != ExecutionStatus.InDiagnosis && Status != ExecutionStatus.InRepair)
            throw new InvalidOperationException("Execução deve estar em diagnóstico ou reparo para aguardar peças.");

        Status = ExecutionStatus.WaitingParts;
    }

    public void StartRepair()
    {
        if (Status != ExecutionStatus.InDiagnosis && Status != ExecutionStatus.WaitingParts)
            throw new InvalidOperationException("Execução deve estar em diagnóstico ou aguardando peças para iniciar reparo.");

        Status = ExecutionStatus.InRepair;
        ProgressPercent = 50;
    }

    public void UpdateProgress(int percent, string? repairNotes = null)
    {
        if (Status != ExecutionStatus.InRepair)
            throw new InvalidOperationException("Só pode atualizar progresso durante o reparo.");

        if (percent < 0 || percent > 100)
            throw new ArgumentException("Progresso deve estar entre 0 e 100.", nameof(percent));

        ProgressPercent = percent;
        if (!string.IsNullOrWhiteSpace(repairNotes))
            RepairNotes = repairNotes;
    }

    public void Complete(string? finalNotes = null)
    {
        if (Status != ExecutionStatus.InRepair)
            throw new InvalidOperationException("Só pode concluir durante o reparo.");

        if (!string.IsNullOrWhiteSpace(finalNotes))
            RepairNotes = finalNotes;

        Status = ExecutionStatus.Completed;
        ProgressPercent = 100;
        CompletedAt = DateTime.UtcNow;
    }

    public void Fail(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Motivo da falha é obrigatório.", nameof(reason));

        FailureReason = reason;
        Status = ExecutionStatus.Failed;
        CompletedAt = DateTime.UtcNow;
    }

    public void Pause()
    {
        if (Status != ExecutionStatus.InDiagnosis && Status != ExecutionStatus.InRepair)
            throw new InvalidOperationException("Só pode pausar durante diagnóstico ou reparo.");

        Status = ExecutionStatus.Paused;
    }

    public void Resume()
    {
        if (Status != ExecutionStatus.Paused)
            throw new InvalidOperationException("Só pode retomar execução pausada.");

        Status = ProgressPercent < 50 ? ExecutionStatus.InDiagnosis : ExecutionStatus.InRepair;
    }

    public void SetEstimatedCompletion(DateTime estimatedAt)
    {
        if (estimatedAt <= DateTime.UtcNow)
            throw new ArgumentException("Data estimada deve ser no futuro.", nameof(estimatedAt));

        EstimatedCompletionAt = estimatedAt;
    }

    public void UpdatePriority(int priority)
    {
        if (priority < 1 || priority > 5)
            throw new ArgumentException("Prioridade deve estar entre 1 e 5.", nameof(priority));

        Priority = priority;
    }

    public void Cancel(string reason)
    {
        if (Status == ExecutionStatus.Completed)
            throw new InvalidOperationException("Não é possível cancelar uma execução já concluída.");

        Status = ExecutionStatus.Cancelled;
        RepairNotes = reason;
    }
}

