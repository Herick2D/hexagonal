using BookManager.Domain.Common;

namespace BookManager.Domain.Catalog.ValueObjects;

public sealed class Author : ValueObject
{
    public const int MaxLength = 150;

    public string Value { get; }

    private Author(string value)
    {
        Value = value;
    }

    public static Author Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Autor não pode ser vazio", nameof(value));

        var trimmedValue = value.Trim();

        if (trimmedValue.Length > MaxLength)
            throw new ArgumentException($"Nome do autor não pode exceder {MaxLength} caracteres", nameof(value));

        return new Author(trimmedValue);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(Author author) => author.Value;
}
