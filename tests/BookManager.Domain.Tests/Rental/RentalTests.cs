using BookManager.Domain.Catalog.ValueObjects;
using BookManager.Domain.Enums;
using BookManager.Domain.Identity.ValueObjects;
using BookManager.Domain.Rental.Entities;
using BookManager.Domain.Rental.Exceptions;

namespace BookManager.Domain.Tests.Rental;

public static class RentalTests
{
    public static void RunAll()
    {
        TestRunner.Section("Rental Aggregate Tests");

        TestRunner.Run("Deve criar aluguel com dados válidos", Deve_criar_aluguel_valido);
        TestRunner.Run("Não deve criar aluguel excedendo limite", Nao_deve_criar_excedendo_limite);
        TestRunner.Run("Deve gerar evento BookRented ao criar", Deve_gerar_evento_ao_criar);

        TestRunner.Run("Deve devolver livro ativo", Deve_devolver_livro_ativo);
        TestRunner.Run("Não deve devolver livro já devolvido", Nao_deve_devolver_duas_vezes);

        TestRunner.Run("Deve solicitar extensão de aluguel ativo", Deve_solicitar_extensao);
        TestRunner.Run("Não deve solicitar extensão de devolvido", Nao_deve_estender_devolvido);
        TestRunner.Run("Não deve solicitar segunda extensão", Nao_deve_solicitar_segunda_extensao);
        TestRunner.Run("Deve aprovar extensão pendente", Deve_aprovar_extensao);
        TestRunner.Run("Deve rejeitar extensão pendente", Deve_rejeitar_extensao);
    }


    static void Deve_criar_aluguel_valido()
    {
        var bookId = BookId.CreateNew();
        var memberId = MemberId.CreateNew();

        var rental = Domain.Rental.Entities.Rental.Create(bookId, memberId, 0);

        Assert.Equal(bookId.Value, rental.BookId.Value);
        Assert.Equal(memberId.Value, rental.MemberId.Value);
        Assert.Equal(RentalStatus.Active, rental.Status);
        Assert.True(rental.Period.IsActive(), "Aluguel deveria estar ativo");
    }

    static void Nao_deve_criar_excedendo_limite()
    {
        var bookId = BookId.CreateNew();
        var memberId = MemberId.CreateNew();

        Assert.Throws<RentalDomainException>(() =>
            Domain.Rental.Entities.Rental.Create(bookId, memberId, 3));
    }

    static void Deve_gerar_evento_ao_criar()
    {
        var bookId = BookId.CreateNew();
        var memberId = MemberId.CreateNew();

        var rental = Domain.Rental.Entities.Rental.Create(bookId, memberId, 0);

        Assert.Equal(1, rental.DomainEvents.Count);
    }


    static void Deve_devolver_livro_ativo()
    {
        var rental = CriarAluguel();

        rental.Return();

        Assert.Equal(RentalStatus.Returned, rental.Status);
        Assert.False(rental.IsActive(), "Não deveria estar ativo após devolução");
        Assert.NotNull(rental.Period.ReturnDate);
    }

    static void Nao_deve_devolver_duas_vezes()
    {
        var rental = CriarAluguel();
        rental.Return();

        Assert.Throws<RentalDomainException>(() => rental.Return());
    }


    static void Deve_solicitar_extensao()
    {
        var rental = CriarAluguel();

        rental.RequestExtension();

        Assert.True(rental.HasPendingExtensionRequest(), "Deveria ter solicitação pendente");
        Assert.NotNull(rental.ExtensionRequest);
        Assert.Equal(ExtensionRequestStatus.Pending, rental.ExtensionRequest!.Status);
    }

    static void Nao_deve_estender_devolvido()
    {
        var rental = CriarAluguel();
        rental.Return();

        Assert.Throws<RentalDomainException>(() => rental.RequestExtension());
    }

    static void Nao_deve_solicitar_segunda_extensao()
    {
        var rental = CriarAluguel();
        rental.RequestExtension();
        
        var librarianId = MemberId.CreateNew();
        rental.ApproveExtension(librarianId);

        Assert.Throws<RentalDomainException>(() => rental.RequestExtension());
    }

    static void Deve_aprovar_extensao()
    {
        var rental = CriarAluguel();
        var dueDateAntes = rental.Period.DueDate;
        rental.RequestExtension();
        var librarianId = MemberId.CreateNew();

        rental.ApproveExtension(librarianId);

        Assert.True(rental.Period.DueDate > dueDateAntes, "DueDate deveria ter aumentado");
        Assert.Equal(1, rental.ExtensionCount);
        Assert.Equal(ExtensionRequestStatus.Approved, rental.ExtensionRequest!.Status);
    }

    static void Deve_rejeitar_extensao()
    {
        var rental = CriarAluguel();
        rental.RequestExtension();
        var librarianId = MemberId.CreateNew();

        rental.RejectExtension(librarianId, "Livro tem fila de espera");

        Assert.Equal(0, rental.ExtensionCount);
        Assert.Equal(ExtensionRequestStatus.Rejected, rental.ExtensionRequest!.Status);
        Assert.Equal("Livro tem fila de espera", rental.ExtensionRequest!.RejectionReason);
    }
    
    static Domain.Rental.Entities.Rental CriarAluguel()
    {
        var bookId = BookId.CreateNew();
        var memberId = MemberId.CreateNew();
        return Domain.Rental.Entities.Rental.Create(bookId, memberId, 0);
    }
}
