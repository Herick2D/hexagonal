using BookManager.Domain.Common;

namespace BookManager.Domain.Catalog.ValueObjects;


public sealed class Title : ValueObject
{
    public const int MaxLength = 200;

    public string Value { get; }

    private Title(string value)
    {
        Value = value;
    }
    
    public static Title Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Título não pode ser vazio", nameof(value));

        var trimmedValue = value.Trim();

        if (trimmedValue.Length > MaxLength)
            throw new ArgumentException($"Título não pode exceder {MaxLength} caracteres", nameof(value));

        return new Title(trimmedValue);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(Title title) => title.Value;
}
