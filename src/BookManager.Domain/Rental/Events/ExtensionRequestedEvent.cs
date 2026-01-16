using BookManager.Domain.Catalog.ValueObjects;
using BookManager.Domain.Common;
using BookManager.Domain.Identity.ValueObjects;
using BookManager.Domain.Rental.ValueObjects;

namespace BookManager.Domain.Rental.Events;

public sealed record ExtensionRequestedEvent(
    RentalId RentalId,
    BookId BookId,
    MemberId MemberId,
    DateTime CurrentDueDate,
    DateTime RequestedDueDate,
    DateTime OccurredAt
) : IDomainEvent
{
    public static ExtensionRequestedEvent Create(
        RentalId rentalId,
        BookId bookId,
        MemberId memberId,
        DateTime currentDueDate,
        DateTime requestedDueDate)
        => new(rentalId, bookId, memberId, currentDueDate, requestedDueDate, DateTime.UtcNow);
}
