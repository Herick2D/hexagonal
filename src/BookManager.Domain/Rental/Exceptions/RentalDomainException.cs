using BookManager.Domain.Common;

namespace BookManager.Domain.Rental.Exceptions;

public class RentalDomainException : DomainException
{
    public RentalDomainException(string code, string message) 
        : base(code, message)
    {
    }

    public static RentalDomainException BookNotAvailable(string bookTitle) 
        => new("RENTAL_BOOK_NOT_AVAILABLE", $"O livro '{bookTitle}' não está disponível para aluguel");

    public static RentalDomainException MaxRentalsReached(int maxRentals) 
        => new("RENTAL_MAX_REACHED", $"Você já atingiu o limite máximo de {maxRentals} aluguéis simultâneos");

    public static RentalDomainException AlreadyReturned() 
        => new("RENTAL_ALREADY_RETURNED", "Este aluguel já foi devolvido");

    public static RentalDomainException ExtensionAlreadyRequested() 
        => new("RENTAL_EXTENSION_ALREADY_REQUESTED", "Já existe uma solicitação de extensão pendente para este aluguel");

    public static RentalDomainException ExtensionLimitReached() 
        => new("RENTAL_EXTENSION_LIMIT", "Este aluguel já foi estendido o número máximo de vezes permitido");

    public static RentalDomainException CannotExtendOverdue() 
        => new("RENTAL_CANNOT_EXTEND_OVERDUE", "Não é possível solicitar extensão para um aluguel vencido");

    public static RentalDomainException CannotApproveOverdue() 
        => new("RENTAL_CANNOT_APPROVE_OVERDUE", "Não é possível aprovar extensão de um aluguel que já está vencido");

    public static RentalDomainException NoExtensionRequest() 
        => new("RENTAL_NO_EXTENSION_REQUEST", "Não há solicitação de extensão pendente para este aluguel");

    public static RentalDomainException RentalNotFound() 
        => new("RENTAL_NOT_FOUND", "Aluguel não encontrado");

    public static RentalDomainException MemberInactive() 
        => new("RENTAL_MEMBER_INACTIVE", "Membro está inativo e não pode realizar aluguéis");
}
