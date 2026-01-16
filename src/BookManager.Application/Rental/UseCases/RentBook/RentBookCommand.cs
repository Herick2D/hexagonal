using BookManager.Application.Common;
using BookManager.Application.Common.Interfaces;
using BookManager.Application.Rental.DTOs;

namespace BookManager.Application.Rental.UseCases.RentBook;

public sealed record RentBookCommand : ICommand<Result<RentalDto>>
{
    public Guid BookId { get; init; }
    
    public Guid MemberId { get; init; }
}
