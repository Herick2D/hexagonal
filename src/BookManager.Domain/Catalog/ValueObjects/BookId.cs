using BookManager.Domain.Common;

namespace BookManager.Domain.Catalog.ValueObjects;

public sealed class BookId : ValueObject
{
    public Guid Value { get; }

    private BookId(Guid value)
    {
        Value = value;
    }
    
    public static BookId CreateNew() => new(Guid.NewGuid());
    
    public static BookId From(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("BookId não pode ser vazio", nameof(value));

        return new BookId(value);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();

    public static implicit operator Guid(BookId bookId) => bookId.Value;
}
