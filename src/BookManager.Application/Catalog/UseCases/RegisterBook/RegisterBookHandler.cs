using BookManager.Application.Catalog.DTOs;
using BookManager.Application.Common;
using BookManager.Application.Common.Interfaces;
using BookManager.Domain.Catalog.Entities;
using BookManager.Domain.Catalog.ValueObjects;
using BookManager.Ports.Outbound.Persistence;

namespace BookManager.Application.Catalog.UseCases.RegisterBook;

public sealed class RegisterBookHandler 
    : ICommandHandler<RegisterBookCommand, Result<BookDto>>
{
    private readonly IBookRepository _bookRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterBookHandler(
        IBookRepository bookRepository,
        IUnitOfWork unitOfWork)
    {
        _bookRepository = bookRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<BookDto>> HandleAsync(
        RegisterBookCommand command,
        CancellationToken cancellationToken = default)
    {
        Title title;
        Author author;
        ISBN isbn;

        try
        {
            title = Title.Create(command.Title);
            author = Author.Create(command.Author);
            isbn = ISBN.Create(command.Isbn);
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<BookDto>(ex.Message, "VALIDATION_ERROR");
        }

        if (await _bookRepository.ExistsByIsbnAsync(isbn, cancellationToken))
        {
            return Result.Failure<BookDto>(
                $"Já existe um livro cadastrado com o ISBN '{isbn}'",
                "ISBN_ALREADY_EXISTS");
        }

        if (command.TotalCopies < 1)
        {
            return Result.Failure<BookDto>(
                "A quantidade de cópias deve ser pelo menos 1",
                "INVALID_COPIES");
        }

        var book = Book.Register(title, author, isbn, command.TotalCopies);

        await _bookRepository.AddAsync(book, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = new BookDto
        {
            Id = book.Id.Value,
            Title = book.Title.Value,
            Author = book.Author.Value,
            Isbn = book.Isbn.Value,
            TotalCopies = book.TotalCopies,
            AvailableCopies = book.AvailableCopies,
            Status = book.Status.ToString(),
            CreatedAt = book.CreatedAt,
            UpdatedAt = book.UpdatedAt
        };

        return Result.Success(dto);
    }
}
