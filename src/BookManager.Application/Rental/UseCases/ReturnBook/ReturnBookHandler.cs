using BookManager.Application.Common;
using BookManager.Application.Common.Interfaces;
using BookManager.Application.Rental.DTOs;
using BookManager.Domain.Identity.ValueObjects;
using BookManager.Domain.Rental.Exceptions;
using BookManager.Domain.Rental.ValueObjects;
using BookManager.Ports.Outbound.Persistence;

namespace BookManager.Application.Rental.UseCases.ReturnBook;

public sealed class ReturnBookHandler 
    : ICommandHandler<ReturnBookCommand, Result<RentalDto>>
{
    private readonly IRentalRepository _rentalRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ReturnBookHandler(
        IRentalRepository rentalRepository,
        IBookRepository bookRepository,
        IUnitOfWork unitOfWork)
    {
        _rentalRepository = rentalRepository;
        _bookRepository = bookRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<RentalDto>> HandleAsync(
        ReturnBookCommand command,
        CancellationToken cancellationToken = default)
    {
        var rentalId = RentalId.From(command.RentalId);
        var rental = await _rentalRepository.GetByIdAsync(rentalId, cancellationToken);

        if (rental is null)
        {
            return Result.Failure<RentalDto>("Aluguel não encontrado", "RENTAL_NOT_FOUND");
        }

        var memberId = MemberId.From(command.MemberId);
        if (rental.MemberId != memberId)
        {
            return Result.Failure<RentalDto>(
                "Você não pode devolver um aluguel de outro membro",
                "UNAUTHORIZED");
        }

        var book = await _bookRepository.GetByIdAsync(rental.BookId, cancellationToken);
        
        if (book is null)
        {
            return Result.Failure<RentalDto>("Livro não encontrado", "BOOK_NOT_FOUND");
        }

        try
        {
            rental.Return();
            book.ReleaseCopy();
        }
        catch (RentalDomainException ex)
        {
            return Result.Failure<RentalDto>(ex.Message, ex.Code);
        }

        await _rentalRepository.UpdateAsync(rental, cancellationToken);
        await _bookRepository.UpdateAsync(book, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = new RentalDto
        {
            Id = rental.Id.Value,
            BookId = book.Id.Value,
            BookTitle = book.Title.Value,
            BookIsbn = book.Isbn.Value,
            MemberId = rental.MemberId.Value,
            MemberName = string.Empty,
            StartDate = rental.Period.StartDate,
            DueDate = rental.Period.DueDate,
            ReturnDate = rental.Period.ReturnDate,
            Status = rental.Status.ToString(),
            IsOverdue = false,
            DaysUntilDue = 0,
            ExtensionCount = rental.ExtensionCount,
            CanRequestExtension = false
        };

        return Result.Success(dto);
    }
}
