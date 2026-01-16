using BookManager.Application.Common;
using BookManager.Application.Common.Interfaces;
using BookManager.Application.Rental.DTOs;

namespace BookManager.Application.Rental.UseCases.RequestExtension;


public sealed record RequestExtensionCommand : ICommand<Result<RentalDto>>
{
    public Guid RentalId { get; init; }
    public Guid MemberId { get; init; }
}
