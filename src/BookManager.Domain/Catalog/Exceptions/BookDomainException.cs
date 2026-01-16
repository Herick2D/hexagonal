using BookManager.Domain.Common;

namespace BookManager.Domain.Catalog.Exceptions;

public class BookDomainException : DomainException
{
    public BookDomainException(string code, string message) 
        : base(code, message)
    {
    }

    public static BookDomainException NoCopiesAvailable(string bookTitle) 
        => new("BOOK_NO_COPIES", $"Não há cópias disponíveis do livro '{bookTitle}'");

    public static BookDomainException InvalidCopiesCount() 
        => new("BOOK_INVALID_COPIES", "A quantidade de cópias não pode ser negativa");

    public static BookDomainException CannotRemoveWithActiveRentals(string bookTitle) 
        => new("BOOK_HAS_ACTIVE_RENTALS", $"O livro '{bookTitle}' não pode ser removido pois possui aluguéis ativos");

    public static BookDomainException AlreadyInactive() 
        => new("BOOK_ALREADY_INACTIVE", "O livro já está inativo");

    public static BookDomainException CannotReduceBelowRented(int currentlyRented) 
        => new("BOOK_COPIES_BELOW_RENTED", $"Não é possível reduzir para menos de {currentlyRented} cópias (quantidade atualmente alugada)");
}
