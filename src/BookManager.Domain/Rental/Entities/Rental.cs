using BookManager.Domain.Catalog.ValueObjects;
using BookManager.Domain.Common;
using BookManager.Domain.Enums;
using BookManager.Domain.Identity.ValueObjects;
using BookManager.Domain.Rental.Events;
using BookManager.Domain.Rental.Exceptions;
using BookManager.Domain.Rental.ValueObjects;

namespace BookManager.Domain.Rental.Entities;

public sealed class Rental : AggregateRoot<RentalId>
{

    public const int MaxActiveRentalsPerMember = 3;
    
    public const int MaxExtensionsAllowed = 1;

    public BookId BookId { get; private set; } = null!;

    public MemberId MemberId { get; private set; } = null!;

    public RentalPeriod Period { get; private set; } = null!;

    public RentalStatus Status { get; private set; }

    public int ExtensionCount { get; private set; }

    public ExtensionRequest? ExtensionRequest { get; private set; }

    private Rental() { }

    private Rental(
        RentalId id,
        BookId bookId,
        MemberId memberId,
        RentalPeriod period) : base(id)
    {
        BookId = bookId;
        MemberId = memberId;
        Period = period;
        Status = RentalStatus.Active;
        ExtensionCount = 0;
    }

    public static Rental Create(
        BookId bookId,
        MemberId memberId,
        int currentActiveRentals)
    {
        if (currentActiveRentals >= MaxActiveRentalsPerMember)
            throw RentalDomainException.MaxRentalsReached(MaxActiveRentalsPerMember);

        var period = RentalPeriod.CreateNew();
        
        var rental = new Rental(
            RentalId.CreateNew(),
            bookId,
            memberId,
            period);

        rental.AddDomainEvent(BookRentedEvent.Create(
            rental.Id,
            bookId,
            memberId,
            period.StartDate,
            period.DueDate));

        return rental;
    }

    public void Return()
    {
        if (Status == RentalStatus.Returned)
            throw RentalDomainException.AlreadyReturned();

        var wasOverdue = Period.IsOverdue();
        var daysOverdue = Period.DaysOverdue();

        Period = Period.MarkAsReturned();
        Status = RentalStatus.Returned;
        SetUpdatedAt();

        if (ExtensionRequest?.IsPending() == true)
        {
            ExtensionRequest = null;
        }

        AddDomainEvent(BookReturnedEvent.Create(
            Id,
            BookId,
            MemberId,
            wasOverdue,
            daysOverdue));
    }
    
    public void RequestExtension()
    {
        if (Status == RentalStatus.Returned)
            throw RentalDomainException.AlreadyReturned();

        if (Period.IsOverdue())
            throw RentalDomainException.CannotExtendOverdue();

        if (ExtensionRequest?.IsPending() == true)
            throw RentalDomainException.ExtensionAlreadyRequested();

        if (ExtensionCount >= MaxExtensionsAllowed)
            throw RentalDomainException.ExtensionLimitReached();

        ExtensionRequest = ValueObjects.ExtensionRequest.Create(Period.DueDate);
        SetUpdatedAt();

        AddDomainEvent(ExtensionRequestedEvent.Create(
            Id,
            BookId,
            MemberId,
            Period.DueDate,
            ExtensionRequest.RequestedDueDate));
    }

    public void ApproveExtension(MemberId librarianId)
    {
        if (ExtensionRequest == null || !ExtensionRequest.IsPending())
            throw RentalDomainException.NoExtensionRequest();

        if (Period.IsOverdue())
            throw RentalDomainException.CannotApproveOverdue();

        var previousDueDate = Period.DueDate;

        ExtensionRequest = ExtensionRequest.Approve(librarianId);

        Period = Period.Extend();
        ExtensionCount++;
        SetUpdatedAt();

        AddDomainEvent(ExtensionApprovedEvent.Create(
            Id,
            MemberId,
            librarianId,
            previousDueDate,
            Period.DueDate));
    }
    
    public void RejectExtension(MemberId librarianId, string? reason = null)
    {
        if (ExtensionRequest == null || !ExtensionRequest.IsPending())
            throw RentalDomainException.NoExtensionRequest();

        ExtensionRequest = ExtensionRequest.Reject(librarianId, reason);
        SetUpdatedAt();

        AddDomainEvent(ExtensionRejectedEvent.Create(
            Id,
            MemberId,
            librarianId,
            reason));
    }

    public void CheckAndUpdateOverdueStatus()
    {
        if (Status == RentalStatus.Active && Period.IsOverdue())
        {
            Status = RentalStatus.Overdue;
            SetUpdatedAt();
        }
    }

    public bool IsActive() => Status != RentalStatus.Returned;

    public bool IsOverdue() => Period.IsOverdue();

    public bool HasPendingExtensionRequest() => ExtensionRequest?.IsPending() == true;

    public bool CanRequestExtension() => 
        IsActive() && 
        !Period.IsOverdue() && 
        !HasPendingExtensionRequest() && 
        ExtensionCount < MaxExtensionsAllowed;
}
