using BookManager.Domain.Common;
using BookManager.Domain.Identity.ValueObjects;
using BookManager.Domain.Rental.ValueObjects;

namespace BookManager.Domain.Rental.Events;

public sealed record ExtensionApprovedEvent(
    RentalId RentalId,
    MemberId MemberId,
    MemberId ApprovedBy,
    DateTime PreviousDueDate,
    DateTime NewDueDate,
    DateTime OccurredAt
) : IDomainEvent
{
    public static ExtensionApprovedEvent Create(
        RentalId rentalId,
        MemberId memberId,
        MemberId approvedBy,
        DateTime previousDueDate,
        DateTime newDueDate)
        => new(rentalId, memberId, approvedBy, previousDueDate, newDueDate, DateTime.UtcNow);
}
