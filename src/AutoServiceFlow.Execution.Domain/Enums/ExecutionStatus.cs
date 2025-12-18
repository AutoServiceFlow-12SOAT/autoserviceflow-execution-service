namespace AutoServiceFlow.Execution.Domain.Enums;

public enum ExecutionStatus
{
    InQueue = 0,
    Assigned = 1,
    InDiagnosis = 2,
    WaitingParts = 3,
    InRepair = 4,
    Completed = 5,
    Failed = 6,
    Paused = 7,
    Cancelled = 8
}
