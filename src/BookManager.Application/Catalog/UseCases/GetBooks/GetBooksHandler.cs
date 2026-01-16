using BookManager.Application.Catalog.DTOs;
using BookManager.Application.Common;
using BookManager.Application.Common.Interfaces;
using BookManager.Ports.Outbound.Persistence;

namespace BookManager.Application.Catalog.UseCases.GetBooks;

public sealed class GetBooksHandler 
    : IQueryHandler<GetBooksQuery, Result<IReadOnlyList<BookSummaryDto>>>
{
    private readonly IBookRepository _bookRepository;

    public GetBooksHandler(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<Result<IReadOnlyList<BookSummaryDto>>> HandleAsync(
        GetBooksQuery query,
        CancellationToken cancellationToken = default)
    {
        var books = string.IsNullOrWhiteSpace(query.SearchTerm)
            ? await _bookRepository.GetPagedAsync(query.Page, query.PageSize, cancellationToken)
            : await _bookRepository.SearchByTitleAsync(query.SearchTerm, cancellationToken);

        var dtos = books.Select(book => new BookSummaryDto
        {
            Id = book.Id.Value,
            Title = book.Title.Value,
            Author = book.Author.Value,
            Isbn = book.Isbn.Value,
            AvailableCopies = book.AvailableCopies
        }).ToList();

        return Result.Success<IReadOnlyList<BookSummaryDto>>(dtos);
    }
}
