using BookManager.Domain.Common;

namespace BookManager.Domain.Identity.ValueObjects;

public sealed class FullName : ValueObject
{
    public const int MaxLength = 200;
    public const int MinLength = 2;

    public string Value { get; }

    private FullName(string value)
    {
        Value = value;
    }

    public static FullName Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Nome não pode ser vazio", nameof(value));

        var trimmedValue = value.Trim();

        if (trimmedValue.Length < MinLength)
            throw new ArgumentException($"Nome deve ter pelo menos {MinLength} caracteres", nameof(value));

        if (trimmedValue.Length > MaxLength)
            throw new ArgumentException($"Nome não pode exceder {MaxLength} caracteres", nameof(value));

        return new FullName(trimmedValue);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(FullName fullName) => fullName.Value;
}
