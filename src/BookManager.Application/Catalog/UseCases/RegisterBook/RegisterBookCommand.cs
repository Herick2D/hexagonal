using BookManager.Application.Catalog.DTOs;
using BookManager.Application.Common;
using BookManager.Application.Common.Interfaces;

namespace BookManager.Application.Catalog.UseCases.RegisterBook;

public sealed record RegisterBookCommand : ICommand<Result<BookDto>>
{
    public string Title { get; init; } = string.Empty;

    public string Author { get; init; } = string.Empty;

    public string Isbn { get; init; } = string.Empty;

    public int TotalCopies { get; init; }
}
