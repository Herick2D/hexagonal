using BookManager.Domain.Catalog.ValueObjects;
using BookManager.Domain.Common;
using BookManager.Domain.Identity.ValueObjects;
using BookManager.Domain.Rental.ValueObjects;

namespace BookManager.Domain.Rental.Events;

public sealed record BookReturnedEvent(
    RentalId RentalId,
    BookId BookId,
    MemberId MemberId,
    DateTime ReturnedAt,
    bool WasOverdue,
    int DaysOverdue,
    DateTime OccurredAt
) : IDomainEvent
{
    public static BookReturnedEvent Create(
        RentalId rentalId,
        BookId bookId,
        MemberId memberId,
        bool wasOverdue,
        int daysOverdue)
        => new(rentalId, bookId, memberId, DateTime.UtcNow, wasOverdue, daysOverdue, DateTime.UtcNow);
}
