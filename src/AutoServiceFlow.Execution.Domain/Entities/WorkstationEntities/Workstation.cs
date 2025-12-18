using AutoServiceFlow.Execution.Domain.Enums;
using AutoServiceFlow.Execution.Domain.ValueObjects.Workstations;

namespace AutoServiceFlow.Execution.Domain.Entities.WorkstationEntities;

public class Workstation
{
    public Guid Id { get; private set; }
    public WorkstationName Name { get; private set; } = null!;
    public string Description { get; private set; } = string.Empty;
    public WorkstationStatus Status { get; private set; }
    public Guid? CurrentExecutionId { get; private set; }
    public Guid? CurrentTechnicianId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public bool IsActive { get; private set; }

    private Workstation() { }

    public static Workstation Create(string name, string description)
    {
        return new Workstation
        {
            Id = Guid.NewGuid(),
            Name = WorkstationName.Create(name),
            Description = description,
            Status = WorkstationStatus.Available,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };
    }

    public void AssignToExecution(Guid executionId, Guid technicianId)
    {
        if (Status != WorkstationStatus.Available)
            throw new InvalidOperationException("Estação não está disponível para uso.");

        CurrentExecutionId = executionId;
        CurrentTechnicianId = technicianId;
        Status = WorkstationStatus.InUse;
    }

    public void Release()
    {
        CurrentExecutionId = null;
        CurrentTechnicianId = null;
        Status = WorkstationStatus.Available;
    }

    public void SetMaintenance()
    {
        if (Status == WorkstationStatus.InUse)
            throw new InvalidOperationException("Estação não pode entrar em manutenção enquanto está em uso.");

        Status = WorkstationStatus.Maintenance;
    }

    public void FinishMaintenance()
    {
        if (Status != WorkstationStatus.Maintenance)
            throw new InvalidOperationException("Estação não está em manutenção.");

        Status = WorkstationStatus.Available;
    }

    public void Update(string name, string description)
    {
        Name = WorkstationName.Create(name);
        Description = description;
    }

    public void Deactivate()
    {
        if (Status == WorkstationStatus.InUse)
            throw new InvalidOperationException("Estação não pode ser desativada enquanto está em uso.");

        IsActive = false;
        Status = WorkstationStatus.Inactive;
    }

    public void Activate()
    {
        IsActive = true;
        Status = WorkstationStatus.Available;
    }
}

