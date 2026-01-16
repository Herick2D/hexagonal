using BookManager.Domain.Catalog.ValueObjects;
using BookManager.Domain.Common;

namespace BookManager.Domain.Catalog.Events;


public sealed record BookCopiesUpdatedEvent(
    BookId BookId,
    int PreviousTotalCopies,
    int NewTotalCopies,
    int AvailableCopies,
    DateTime OccurredAt
) : IDomainEvent
{
    public static BookCopiesUpdatedEvent Create(
        BookId bookId, 
        int previousTotal, 
        int newTotal, 
        int available)
        => new(bookId, previousTotal, newTotal, available, DateTime.UtcNow);
}
