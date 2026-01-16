using BookManager.Domain.Common;

namespace BookManager.Domain.Identity.ValueObjects;

public sealed class MemberId : ValueObject
{
    public Guid Value { get; }

    private MemberId(Guid value)
    {
        Value = value;
    }

    public static MemberId CreateNew() => new(Guid.NewGuid());

    public static MemberId From(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("MemberId não pode ser vazio", nameof(value));

        return new MemberId(value);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();

    public static implicit operator Guid(MemberId memberId) => memberId.Value;
}
