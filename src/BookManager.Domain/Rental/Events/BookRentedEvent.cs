using BookManager.Domain.Catalog.ValueObjects;
using BookManager.Domain.Common;
using BookManager.Domain.Identity.ValueObjects;
using BookManager.Domain.Rental.ValueObjects;

namespace BookManager.Domain.Rental.Events;

public sealed record BookRentedEvent(
    RentalId RentalId,
    BookId BookId,
    MemberId MemberId,
    DateTime StartDate,
    DateTime DueDate,
    DateTime OccurredAt
) : IDomainEvent
{
    public static BookRentedEvent Create(
        RentalId rentalId,
        BookId bookId,
        MemberId memberId,
        DateTime startDate,
        DateTime dueDate)
        => new(rentalId, bookId, memberId, startDate, dueDate, DateTime.UtcNow);
}
