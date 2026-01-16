using BookManager.Domain.Common;
using BookManager.Domain.Identity.ValueObjects;
using BookManager.Domain.Rental.ValueObjects;

namespace BookManager.Domain.Rental.Events;

public sealed record ExtensionRejectedEvent(
    RentalId RentalId,
    MemberId MemberId,
    MemberId RejectedBy,
    string? Reason,
    DateTime OccurredAt
) : IDomainEvent
{
    public static ExtensionRejectedEvent Create(
        RentalId rentalId,
        MemberId memberId,
        MemberId rejectedBy,
        string? reason)
        => new(rentalId, memberId, rejectedBy, reason, DateTime.UtcNow);
}
