using System.Text.RegularExpressions;
using BookManager.Domain.Common;

namespace BookManager.Domain.Identity.ValueObjects;

public sealed partial class Email : ValueObject
{
    public const int MaxLength = 256;

    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }

    public static Email Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Email não pode ser vazio", nameof(value));

        var trimmedValue = value.Trim().ToLowerInvariant();

        if (trimmedValue.Length > MaxLength)
            throw new ArgumentException($"Email não pode exceder {MaxLength} caracteres", nameof(value));

        if (!IsValidEmail(trimmedValue))
            throw new ArgumentException("Formato de email inválido", nameof(value));

        return new Email(trimmedValue);
    }
    
    public static Email? TryCreate(string value)
    {
        try
        {
            return Create(value);
        }
        catch
        {
            return null;
        }
    }

    private static bool IsValidEmail(string email)
    {
        return EmailRegex().IsMatch(email);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(Email email) => email.Value;

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase)]
    private static partial Regex EmailRegex();
}
