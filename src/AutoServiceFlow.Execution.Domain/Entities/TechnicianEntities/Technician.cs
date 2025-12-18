using AutoServiceFlow.Execution.Domain.Enums;
using AutoServiceFlow.Execution.Domain.ValueObjects.Technicians;

namespace AutoServiceFlow.Execution.Domain.Entities.TechnicianEntities;

public class Technician
{
    public Guid Id { get; private set; }
    public TechnicianName Name { get; private set; } = null!;
    public string Specialization { get; private set; } = string.Empty;
    public TechnicianStatus Status { get; private set; }
    public Guid? CurrentExecutionId { get; private set; }
    public Guid? CurrentWorkstationId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? LastActivityAt { get; private set; }
    public bool IsActive { get; private set; }

    private Technician() { }

    public static Technician Create(string name, string specialization)
    {
        return new Technician
        {
            Id = Guid.NewGuid(),
            Name = TechnicianName.Create(name),
            Specialization = specialization,
            Status = TechnicianStatus.Available,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };
    }

    public void AssignToExecution(Guid executionId, Guid workstationId)
    {
        if (Status != TechnicianStatus.Available)
            throw new InvalidOperationException("Técnico não está disponível para atribuição.");

        CurrentExecutionId = executionId;
        CurrentWorkstationId = workstationId;
        Status = TechnicianStatus.Busy;
        LastActivityAt = DateTime.UtcNow;
    }

    public void ReleaseFromExecution()
    {
        CurrentExecutionId = null;
        CurrentWorkstationId = null;
        Status = TechnicianStatus.Available;
        LastActivityAt = DateTime.UtcNow;
    }

    public void GoOnBreak()
    {
        if (Status == TechnicianStatus.Busy)
            throw new InvalidOperationException("Técnico não pode pausar enquanto está em uma execução.");

        Status = TechnicianStatus.OnBreak;
        LastActivityAt = DateTime.UtcNow;
    }

    public void GoOnline()
    {
        if (Status == TechnicianStatus.Busy)
            return;

        Status = TechnicianStatus.Available;
        LastActivityAt = DateTime.UtcNow;
    }

    public void GoOffline()
    {
        if (Status == TechnicianStatus.Busy)
            throw new InvalidOperationException("Técnico não pode ficar offline enquanto está em uma execução.");

        Status = TechnicianStatus.Offline;
        LastActivityAt = DateTime.UtcNow;
    }

    public void Update(string name, string specialization)
    {
        Name = TechnicianName.Create(name);
        Specialization = specialization;
    }

    public void Deactivate()
    {
        if (Status == TechnicianStatus.Busy)
            throw new InvalidOperationException("Técnico não pode ser desativado enquanto está em uma execução.");

        IsActive = false;
        Status = TechnicianStatus.Offline;
    }

    public void Activate()
    {
        IsActive = true;
        Status = TechnicianStatus.Available;
    }
}

