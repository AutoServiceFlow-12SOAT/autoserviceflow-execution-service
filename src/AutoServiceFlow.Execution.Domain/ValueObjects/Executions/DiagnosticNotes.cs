using AutoServiceFlow.Execution.Domain.Common;

namespace AutoServiceFlow.Execution.Domain.ValueObjects.Executions;

public class DiagnosticNotes : ValueObject
{
    public string Value { get; private set; }
    public bool IsEmpty => string.IsNullOrEmpty(Value);

    private DiagnosticNotes(string value)
    {
        Value = value;
    }

    public static DiagnosticNotes Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Notas de diagnóstico não podem ser vazias.", nameof(value));

        if (value.Length > 2000)
            throw new ArgumentException("Notas de diagnóstico devem ter no máximo 2000 caracteres.", nameof(value));

        return new DiagnosticNotes(value.Trim());
    }

    public static DiagnosticNotes Empty() => new(string.Empty);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}

