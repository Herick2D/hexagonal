using BookManager.Domain.Catalog.ValueObjects;
using BookManager.Domain.Common;

namespace BookManager.Domain.Catalog.Events;

public sealed record BookRegisteredEvent(
    BookId BookId,
    string Title,
    string Author,
    string Isbn,
    int TotalCopies,
    DateTime OccurredAt
) : IDomainEvent
{
    public static BookRegisteredEvent Create(BookId bookId, string title, string author, string isbn, int totalCopies)
        => new(bookId, title, author, isbn, totalCopies, DateTime.UtcNow);
}
