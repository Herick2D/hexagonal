using System.Text.RegularExpressions;
using BookManager.Domain.Common;

namespace BookManager.Domain.Catalog.ValueObjects;

public sealed partial class ISBN : ValueObject
{
    public string Value { get; }

    private ISBN(string value)
    {
        Value = value;
    }
    
    public static ISBN Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("ISBN não pode ser vazio", nameof(value));

        var normalizedValue = NormalizeIsbn(value);

        if (!IsValidFormat(normalizedValue))
            throw new ArgumentException("ISBN deve ter 10 ou 13 dígitos válidos", nameof(value));

        return new ISBN(normalizedValue);
    }
    
    public static ISBN? TryCreate(string value)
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

    private static string NormalizeIsbn(string value)
    {
        return IsbnNormalizationRegex().Replace(value.ToUpperInvariant(), "");
    }

    private static bool IsValidFormat(string normalizedIsbn)
    {
        if (normalizedIsbn.Length == 10)
            return IsValidIsbn10(normalizedIsbn);

        if (normalizedIsbn.Length == 13)
            return IsValidIsbn13(normalizedIsbn);

        return false;
    }

    private static bool IsValidIsbn10(string isbn)
    {
        if (!Isbn10Regex().IsMatch(isbn))
            return false;

        int sum = 0;
        for (int i = 0; i < 9; i++)
        {
            sum += (isbn[i] - '0') * (10 - i);
        }

        char lastChar = isbn[9];
        int lastDigit = lastChar == 'X' ? 10 : (lastChar - '0');
        sum += lastDigit;

        return sum % 11 == 0;
    }

    private static bool IsValidIsbn13(string isbn)
    {
        if (!Isbn13Regex().IsMatch(isbn))
            return false;

        int sum = 0;
        for (int i = 0; i < 12; i++)
        {
            int digit = isbn[i] - '0';
            sum += (i % 2 == 0) ? digit : digit * 3;
        }

        int checkDigit = (10 - (sum % 10)) % 10;
        return checkDigit == (isbn[12] - '0');
    }
    
    public string ToFormattedString()
    {
        if (Value.Length == 13)
            return $"{Value[..3]}-{Value[3..4]}-{Value[4..9]}-{Value[9..12]}-{Value[12]}";

        return $"{Value[..1]}-{Value[1..5]}-{Value[5..9]}-{Value[9]}";
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(ISBN isbn) => isbn.Value;

    [GeneratedRegex(@"[^\dX]")]
    private static partial Regex IsbnNormalizationRegex();

    [GeneratedRegex(@"^\d{9}[\dX]$")]
    private static partial Regex Isbn10Regex();

    [GeneratedRegex(@"^\d{13}$")]
    private static partial Regex Isbn13Regex();
}
