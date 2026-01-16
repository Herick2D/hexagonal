using BookManager.Application.Common;
using BookManager.Application.Common.Interfaces;
using BookManager.Application.Rental.DTOs;

namespace BookManager.Application.Rental.UseCases.ReturnBook;

public sealed record ReturnBookCommand : ICommand<Result<RentalDto>>
{
    public Guid RentalId { get; init; }
    public Guid MemberId { get; init; }
}
