using AutoServiceFlow.Execution.Domain.Common;

namespace AutoServiceFlow.Execution.Domain.ValueObjects.Executions;

public class ExecutionCode : ValueObject
{
    public string Value { get; private set; }

    private ExecutionCode(string value)
    {
        Value = value;
    }

    public static ExecutionCode Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Código de execução não pode ser vazio.", nameof(value));

        return new ExecutionCode(value);
    }

    public static ExecutionCode Generate()
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMdd");
        var random = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        return new ExecutionCode($"EXE-{timestamp}{random}");
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}

