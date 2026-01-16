namespace BookManager.Application.Catalog.DTOs;

public sealed record BookDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
    public string Isbn { get; init; } = string.Empty;
    public int TotalCopies { get; init; }
    public int AvailableCopies { get; init; }
    public bool IsAvailable => AvailableCopies > 0;
    public string Status { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

public sealed record BookSummaryDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
    public string Isbn { get; init; } = string.Empty;
    public int AvailableCopies { get; init; }
    public bool IsAvailable => AvailableCopies > 0;
}
