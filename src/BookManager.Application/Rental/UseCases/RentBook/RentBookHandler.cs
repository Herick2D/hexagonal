using BookManager.Application.Common;
using BookManager.Application.Common.Interfaces;
using BookManager.Application.Rental.DTOs;
using BookManager.Domain.Catalog.ValueObjects;
using BookManager.Domain.Identity.ValueObjects;
using BookManager.Domain.Rental.Entities;
using BookManager.Domain.Rental.Exceptions;
using BookManager.Ports.Outbound.Persistence;

namespace BookManager.Application.Rental.UseCases.RentBook;

public sealed class RentBookHandler 
    : ICommandHandler<RentBookCommand, Result<RentalDto>>
{
    private readonly IBookRepository _bookRepository;
    private readonly IRentalRepository _rentalRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RentBookHandler(
        IBookRepository bookRepository,
        IRentalRepository rentalRepository,
        IMemberRepository memberRepository,
        IUnitOfWork unitOfWork)
    {
        _bookRepository = bookRepository;
        _rentalRepository = rentalRepository;
        _memberRepository = memberRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<RentalDto>> HandleAsync(
        RentBookCommand command,
        CancellationToken cancellationToken = default)
    {
        var memberId = MemberId.From(command.MemberId);
        var member = await _memberRepository.GetByIdAsync(memberId, cancellationToken);

        if (member is null)
        {
            return Result.Failure<RentalDto>("Membro não encontrado", "MEMBER_NOT_FOUND");
        }

        if (!member.IsActive)
        {
            return Result.Failure<RentalDto>("Membro está inativo", "MEMBER_INACTIVE");
        }

        var bookId = BookId.From(command.BookId);
        var book = await _bookRepository.GetByIdAsync(bookId, cancellationToken);

        if (book is null)
        {
            return Result.Failure<RentalDto>("Livro não encontrado", "BOOK_NOT_FOUND");
        }

        var hasActiveRental = await _rentalRepository.HasActiveRentalAsync(
            memberId, bookId, cancellationToken);

        if (hasActiveRental)
        {
            return Result.Failure<RentalDto>(
                "Você já possui um aluguel ativo deste livro",
                "ALREADY_RENTED");
        }

        var activeRentalsCount = await _rentalRepository.CountActiveByMemberIdAsync(
            memberId, cancellationToken);

        if (!book.TryReserveCopy())
        {
            return Result.Failure<RentalDto>(
                $"O livro '{book.Title}' não está disponível para aluguel",
                "BOOK_NOT_AVAILABLE");
        }

        Domain.Rental.Entities.Rental rental;
        try
        {
            rental = Domain.Rental.Entities.Rental.Create(bookId, memberId, activeRentalsCount);
        }
        catch (RentalDomainException ex)
        {
            book.ReleaseCopy();
            return Result.Failure<RentalDto>(ex.Message, ex.Code);
        }

        await _bookRepository.UpdateAsync(book, cancellationToken);
        await _rentalRepository.AddAsync(rental, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = new RentalDto
        {
            Id = rental.Id.Value,
            BookId = book.Id.Value,
            BookTitle = book.Title.Value,
            BookIsbn = book.Isbn.Value,
            MemberId = member.Id.Value,
            MemberName = member.Name.Value,
            StartDate = rental.Period.StartDate,
            DueDate = rental.Period.DueDate,
            ReturnDate = rental.Period.ReturnDate,
            Status = rental.Status.ToString(),
            IsOverdue = rental.IsOverdue(),
            DaysUntilDue = rental.Period.DaysUntilDue(),
            ExtensionCount = rental.ExtensionCount,
            CanRequestExtension = rental.CanRequestExtension()
        };

        return Result.Success(dto);
    }
}
