using BookManager.Application.Common;
using BookManager.Application.Common.Interfaces;
using BookManager.Application.Rental.DTOs;
using BookManager.Domain.Identity.ValueObjects;
using BookManager.Domain.Rental.Exceptions;
using BookManager.Domain.Rental.ValueObjects;
using BookManager.Ports.Outbound.Persistence;

namespace BookManager.Application.Rental.UseCases.RequestExtension;


public sealed class RequestExtensionHandler 
    : ICommandHandler<RequestExtensionCommand, Result<RentalDto>>
{
    private readonly IRentalRepository _rentalRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RequestExtensionHandler(
        IRentalRepository rentalRepository,
        IBookRepository bookRepository,
        IUnitOfWork unitOfWork)
    {
        _rentalRepository = rentalRepository;
        _bookRepository = bookRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<RentalDto>> HandleAsync(
        RequestExtensionCommand command,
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
                "Você não pode solicitar extensão de um aluguel de outro membro",
                "UNAUTHORIZED");
        }

        try
        {
            rental.RequestExtension();
        }
        catch (RentalDomainException ex)
        {
            return Result.Failure<RentalDto>(ex.Message, ex.Code);
        }

        await _rentalRepository.UpdateAsync(rental, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var book = await _bookRepository.GetByIdAsync(rental.BookId, cancellationToken);

        var dto = new RentalDto
        {
            Id = rental.Id.Value,
            BookId = rental.BookId.Value,
            BookTitle = book?.Title.Value ?? string.Empty,
            BookIsbn = book?.Isbn.Value ?? string.Empty,
            MemberId = rental.MemberId.Value,
            MemberName = string.Empty,
            StartDate = rental.Period.StartDate,
            DueDate = rental.Period.DueDate,
            ReturnDate = rental.Period.ReturnDate,
            Status = rental.Status.ToString(),
            IsOverdue = rental.IsOverdue(),
            DaysUntilDue = rental.Period.DaysUntilDue(),
            ExtensionCount = rental.ExtensionCount,
            CanRequestExtension = rental.CanRequestExtension(),
            PendingExtensionRequest = rental.ExtensionRequest is not null 
                ? new ExtensionRequestDto
                {
                    RequestedAt = rental.ExtensionRequest.RequestedAt,
                    RequestedDueDate = rental.ExtensionRequest.RequestedDueDate,
                    Status = rental.ExtensionRequest.Status.ToString(),
                    ReviewedAt = rental.ExtensionRequest.ReviewedAt,
                    ReviewedBy = rental.ExtensionRequest.ReviewedBy?.Value
                }
                : null
        };

        return Result.Success(dto);
    }
}
