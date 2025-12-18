using AutoServiceFlow.Execution.Domain.Common;

namespace AutoServiceFlow.Execution.Domain.ValueObjects.Workstations;

public class WorkstationName : ValueObject
{
    public string Value { get; private set; }

    private WorkstationName(string value)
    {
        Value = value;
    }

    public static WorkstationName Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Nome da estação não pode ser vazio.", nameof(value));

        if (value.Length < 2)
            throw new ArgumentException("Nome da estação deve ter pelo menos 2 caracteres.", nameof(value));

        if (value.Length > 50)
            throw new ArgumentException("Nome da estação deve ter no máximo 50 caracteres.", nameof(value));

        return new WorkstationName(value.Trim());
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}

