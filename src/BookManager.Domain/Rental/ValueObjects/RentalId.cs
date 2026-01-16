using BookManager.Domain.Common;

namespace BookManager.Domain.Rental.ValueObjects;

public sealed class RentalId : ValueObject
{
    public Guid Value { get; }

    private RentalId(Guid value)
    {
        Value = value;
    }

    public static RentalId CreateNew() => new(Guid.NewGuid());

    public static RentalId From(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("RentalId não pode ser vazio", nameof(value));

        return new RentalId(value);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();

    public static implicit operator Guid(RentalId rentalId) => rentalId.Value;
}
