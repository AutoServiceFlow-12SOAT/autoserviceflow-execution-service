using AutoServiceFlow.Execution.Domain.Common;

namespace AutoServiceFlow.Execution.Domain.ValueObjects.Technicians;

public class TechnicianName : ValueObject
{
    public string Value { get; private set; }

    private TechnicianName(string value)
    {
        Value = value;
    }

    public static TechnicianName Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Nome do técnico não pode ser vazio.", nameof(value));

        if (value.Length < 2)
            throw new ArgumentException("Nome do técnico deve ter pelo menos 2 caracteres.", nameof(value));

        if (value.Length > 100)
            throw new ArgumentException("Nome do técnico deve ter no máximo 100 caracteres.", nameof(value));

        return new TechnicianName(value.Trim());
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}

