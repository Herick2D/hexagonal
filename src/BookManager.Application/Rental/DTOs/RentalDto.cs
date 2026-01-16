namespace BookManager.Application.Rental.DTOs;

public sealed record RentalDto
{
    public Guid Id { get; init; }
    public Guid BookId { get; init; }
    public string BookTitle { get; init; } = string.Empty;
    public string BookIsbn { get; init; } = string.Empty;
    public Guid MemberId { get; init; }
    public string MemberName { get; init; } = string.Empty;
    public DateTime StartDate { get; init; }
    public DateTime DueDate { get; init; }
    public DateTime? ReturnDate { get; init; }
    public string Status { get; init; } = string.Empty;
    public bool IsOverdue { get; init; }
    public int DaysUntilDue { get; init; }
    public int ExtensionCount { get; init; }
    public bool CanRequestExtension { get; init; }
    public ExtensionRequestDto? PendingExtensionRequest { get; init; }
}

public sealed record ExtensionRequestDto
{
    public DateTime RequestedAt { get; init; }
    public DateTime RequestedDueDate { get; init; }
    public string Status { get; init; } = string.Empty;
    public DateTime? ReviewedAt { get; init; }
    public Guid? ReviewedBy { get; init; }
    public string? RejectionReason { get; init; }
}

public sealed record RentalSummaryDto
{
    public Guid Id { get; init; }
    public string BookTitle { get; init; } = string.Empty;
    public DateTime DueDate { get; init; }
    public string Status { get; init; } = string.Empty;
    public bool IsOverdue { get; init; }
    public bool HasPendingExtension { get; init; }
}
