using BookManager.Domain.Catalog.ValueObjects;
using BookManager.Domain.Common;

namespace BookManager.Domain.Catalog.Events;


public sealed record BookRemovedEvent(
    BookId BookId,
    string Title,
    string Isbn,
    DateTime OccurredAt
) : IDomainEvent
{
    public static BookRemovedEvent Create(BookId bookId, string title, string isbn)
        => new(bookId, title, isbn, DateTime.UtcNow);
}
