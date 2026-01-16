using BookManager.Domain.Common;
using BookManager.Domain.Enums;
using BookManager.Domain.Identity.ValueObjects;

namespace BookManager.Domain.Rental.ValueObjects;

public sealed class ExtensionRequest : ValueObject
{

    public DateTime RequestedAt { get; }
    
    public DateTime RequestedDueDate { get; }

    public ExtensionRequestStatus Status { get; private set; }

    public DateTime? ReviewedAt { get; private set; }

    public MemberId? ReviewedBy { get; private set; }

    public string? RejectionReason { get; private set; }

    private ExtensionRequest(DateTime requestedAt, DateTime requestedDueDate)
    {
        RequestedAt = requestedAt;
        RequestedDueDate = requestedDueDate;
        Status = ExtensionRequestStatus.Pending;
    }

    public static ExtensionRequest Create(DateTime currentDueDate)
    {
        var newDueDate = currentDueDate.AddDays(RentalPeriod.ExtensionDays);
        return new ExtensionRequest(DateTime.UtcNow, newDueDate);
    }

    public static ExtensionRequest Reconstruct(
        DateTime requestedAt,
        DateTime requestedDueDate,
        ExtensionRequestStatus status,
        DateTime? reviewedAt,
        MemberId? reviewedBy,
        string? rejectionReason)
    {
        var request = new ExtensionRequest(requestedAt, requestedDueDate)
        {
            Status = status,
            ReviewedAt = reviewedAt,
            ReviewedBy = reviewedBy,
            RejectionReason = rejectionReason
        };
        return request;
    }

    public bool IsPending() => Status == ExtensionRequestStatus.Pending;

    public bool IsApproved() => Status == ExtensionRequestStatus.Approved;

    public bool IsRejected() => Status == ExtensionRequestStatus.Rejected;

    public ExtensionRequest Approve(MemberId reviewerId)
    {
        if (!IsPending())
            throw new InvalidOperationException("Apenas solicitações pendentes podem ser aprovadas");

        return new ExtensionRequest(RequestedAt, RequestedDueDate)
        {
            Status = ExtensionRequestStatus.Approved,
            ReviewedAt = DateTime.UtcNow,
            ReviewedBy = reviewerId
        };
    }

    public ExtensionRequest Reject(MemberId reviewerId, string? reason = null)
    {
        if (!IsPending())
            throw new InvalidOperationException("Apenas solicitações pendentes podem ser rejeitadas");

        return new ExtensionRequest(RequestedAt, RequestedDueDate)
        {
            Status = ExtensionRequestStatus.Rejected,
            ReviewedAt = DateTime.UtcNow,
            ReviewedBy = reviewerId,
            RejectionReason = reason
        };
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return RequestedAt;
        yield return RequestedDueDate;
        yield return Status;
        yield return ReviewedAt;
        yield return ReviewedBy;
    }
}
