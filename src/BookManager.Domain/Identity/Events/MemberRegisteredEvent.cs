using BookManager.Domain.Common;
using BookManager.Domain.Enums;
using BookManager.Domain.Identity.ValueObjects;

namespace BookManager.Domain.Identity.Events;

public sealed record MemberRegisteredEvent(
    MemberId MemberId,
    string Email,
    string Name,
    MemberRole Role,
    DateTime OccurredAt
) : IDomainEvent
{
    public static MemberRegisteredEvent Create(
        MemberId memberId, 
        string email, 
        string name, 
        MemberRole role)
        => new(memberId, email, name, role, DateTime.UtcNow);
}
