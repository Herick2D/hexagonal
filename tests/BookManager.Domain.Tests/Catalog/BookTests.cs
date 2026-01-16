using BookManager.Domain.Catalog.Entities;
using BookManager.Domain.Catalog.Exceptions;
using BookManager.Domain.Catalog.ValueObjects;
using BookManager.Domain.Enums;

namespace BookManager.Domain.Tests.Catalog;

public static class BookTests
{
    public static void RunAll()
    {
        TestRunner.Section("Book Aggregate Tests");

        TestRunner.Run("Deve criar livro com dados válidos", Deve_criar_livro_com_dados_validos);
        TestRunner.Run("Deve falhar ao criar livro com 0 cópias", Deve_falhar_criar_livro_zero_copias);
        TestRunner.Run("Deve gerar evento BookRegistered ao criar", Deve_gerar_evento_ao_criar);

        TestRunner.Run("Deve atualizar quantidade de cópias", Deve_atualizar_quantidade_copias);
        TestRunner.Run("Não deve reduzir abaixo de cópias alugadas", Nao_deve_reduzir_abaixo_alugadas);

        TestRunner.Run("Deve reservar cópia quando disponível", Deve_reservar_copia_disponivel);
        TestRunner.Run("Não deve reservar quando não há cópias", Nao_deve_reservar_sem_copias);
        TestRunner.Run("Deve liberar cópia após devolução", Deve_liberar_copia);

        TestRunner.Run("Deve remover livro sem aluguéis ativos", Deve_remover_livro_sem_alugueis);
        TestRunner.Run("Não deve remover livro com aluguéis ativos", Nao_deve_remover_com_alugueis);
    }
    
    static void Deve_criar_livro_com_dados_validos()
    {
        var title = Title.Create("Clean Code");
        var author = Author.Create("Robert C. Martin");
        var isbn = ISBN.Create("9780132350884");

        var book = Book.Register(title, author, isbn, 5);

        Assert.Equal("Clean Code", book.Title.Value);
        Assert.Equal("Robert C. Martin", book.Author.Value);
        Assert.Equal(5, book.TotalCopies);
        Assert.Equal(5, book.AvailableCopies);
        Assert.Equal(BookStatus.Active, book.Status);
    }

    static void Deve_falhar_criar_livro_zero_copias()
    {
        var title = Title.Create("Clean Code");
        var author = Author.Create("Robert C. Martin");
        var isbn = ISBN.Create("9780132350884");

        Assert.Throws<BookDomainException>(() => 
            Book.Register(title, author, isbn, 0));
    }

    static void Deve_gerar_evento_ao_criar()
    {
        var title = Title.Create("Clean Code");
        var author = Author.Create("Robert C. Martin");
        var isbn = ISBN.Create("9780132350884");

        var book = Book.Register(title, author, isbn, 5);

        Assert.Equal(1, book.DomainEvents.Count);
    }
    
    static void Deve_atualizar_quantidade_copias()
    {
        var book = CriarLivro(5);

        book.UpdateTotalCopies(10);

        Assert.Equal(10, book.TotalCopies);
        Assert.Equal(10, book.AvailableCopies);
    }

    static void Nao_deve_reduzir_abaixo_alugadas()
    {
        var book = CriarLivro(5);
        book.TryReserveCopy();
        book.TryReserveCopy();

        Assert.Throws<BookDomainException>(() => 
            book.UpdateTotalCopies(1));
    }
    
    static void Deve_reservar_copia_disponivel()
    {
        var book = CriarLivro(3);

        var result = book.TryReserveCopy();

        Assert.True(result, "Deveria reservar com sucesso");
        Assert.Equal(2, book.AvailableCopies);
        Assert.Equal(1, book.RentedCopies);
    }

    static void Nao_deve_reservar_sem_copias()
    {
        var book = CriarLivro(1);
        book.TryReserveCopy();

        var result = book.TryReserveCopy();

        Assert.False(result, "Não deveria conseguir reservar");
        Assert.Equal(0, book.AvailableCopies);
    }

    static void Deve_liberar_copia()
    {
        var book = CriarLivro(2);
        book.TryReserveCopy();
        Assert.Equal(1, book.AvailableCopies);

        book.ReleaseCopy();

        Assert.Equal(2, book.AvailableCopies);
        Assert.Equal(0, book.RentedCopies);
    }
    
    static void Deve_remover_livro_sem_alugueis()
    {
        var book = CriarLivro(3);

        book.Remove();

        Assert.Equal(BookStatus.Inactive, book.Status);
    }

    static void Nao_deve_remover_com_alugueis()
    {
        var book = CriarLivro(3);
        book.TryReserveCopy();

        Assert.Throws<BookDomainException>(() => book.Remove());
    }
    
    static Book CriarLivro(int copies)
    {
        var title = Title.Create("Test Book");
        var author = Author.Create("Test Author");
        var isbn = ISBN.Create("9780132350884");
        return Book.Register(title, author, isbn, copies);
    }
}
