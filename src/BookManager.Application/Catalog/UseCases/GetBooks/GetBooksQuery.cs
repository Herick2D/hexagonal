using BookManager.Application.Catalog.DTOs;
using BookManager.Application.Common;
using BookManager.Application.Common.Interfaces;

namespace BookManager.Application.Catalog.UseCases.GetBooks;

public sealed record GetBooksQuery : IQuery<Result<IReadOnlyList<BookSummaryDto>>>
{
    public string? SearchTerm { get; init; }

    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = 20;
}
