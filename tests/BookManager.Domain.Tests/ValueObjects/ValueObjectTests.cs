using BookManager.Domain.Catalog.ValueObjects;
using BookManager.Domain.Identity.ValueObjects;

namespace BookManager.Domain.Tests.ValueObjects;

public static class ValueObjectTests
{
    public static void RunAll()
    {
        TestRunner.Section("Value Objects Tests");

        TestRunner.Run("Deve criar ISBN-13 válido", Deve_criar_isbn13_valido);
        TestRunner.Run("Deve criar ISBN-10 válido", Deve_criar_isbn10_valido);
        TestRunner.Run("Deve rejeitar ISBN inválido", Deve_rejeitar_isbn_invalido);
        TestRunner.Run("Deve normalizar ISBN com hífens", Deve_normalizar_isbn);

        TestRunner.Run("Deve criar email válido", Deve_criar_email_valido);
        TestRunner.Run("Deve rejeitar email inválido", Deve_rejeitar_email_invalido);
        TestRunner.Run("Deve normalizar email para lowercase", Deve_normalizar_email);

        TestRunner.Run("Deve criar título válido", Deve_criar_titulo_valido);
        TestRunner.Run("Deve rejeitar título vazio", Deve_rejeitar_titulo_vazio);
        TestRunner.Run("Deve rejeitar título muito longo", Deve_rejeitar_titulo_longo);

        TestRunner.Run("Value Objects iguais devem ser iguais", ValueObjects_iguais);
        TestRunner.Run("Value Objects diferentes devem ser diferentes", ValueObjects_diferentes);
    }


    static void Deve_criar_isbn13_valido()
    {
        var isbn = ISBN.Create("9780132350884");
        Assert.Equal("9780132350884", isbn.Value);
    }

    static void Deve_criar_isbn10_valido()
    {
        var isbn = ISBN.Create("0132350882");
        Assert.Equal("0132350882", isbn.Value);
    }

    static void Deve_rejeitar_isbn_invalido()
    {
        Assert.Throws<ArgumentException>(() => ISBN.Create("123"));
        Assert.Throws<ArgumentException>(() => ISBN.Create(""));
        Assert.Throws<ArgumentException>(() => ISBN.Create("abcdefghij"));
    }

    static void Deve_normalizar_isbn()
    {
        var isbn = ISBN.Create("978-0-13-235088-4");
        Assert.Equal("9780132350884", isbn.Value);
    }


    static void Deve_criar_email_valido()
    {
        var email = Email.Create("test@example.com");
        Assert.Equal("test@example.com", email.Value);
    }

    static void Deve_rejeitar_email_invalido()
    {
        Assert.Throws<ArgumentException>(() => Email.Create(""));
        Assert.Throws<ArgumentException>(() => Email.Create("invalid"));
        Assert.Throws<ArgumentException>(() => Email.Create("@domain.com"));
    }

    static void Deve_normalizar_email()
    {
        var email = Email.Create("Test@EXAMPLE.COM");
        Assert.Equal("test@example.com", email.Value);
    }


    static void Deve_criar_titulo_valido()
    {
        var title = Title.Create("Clean Code");
        Assert.Equal("Clean Code", title.Value);
    }

    static void Deve_rejeitar_titulo_vazio()
    {
        Assert.Throws<ArgumentException>(() => Title.Create(""));
        Assert.Throws<ArgumentException>(() => Title.Create("   "));
    }

    static void Deve_rejeitar_titulo_longo()
    {
        var tituloLongo = new string('a', 201);
        Assert.Throws<ArgumentException>(() => Title.Create(tituloLongo));
    }


    static void ValueObjects_iguais()
    {
        var email1 = Email.Create("test@example.com");
        var email2 = Email.Create("test@example.com");

        Assert.True(email1 == email2, "Emails iguais deveriam ser iguais");
        Assert.True(email1.Equals(email2), "Equals deveria retornar true");
    }

    static void ValueObjects_diferentes()
    {
        var email1 = Email.Create("test1@example.com");
        var email2 = Email.Create("test2@example.com");

        Assert.False(email1 == email2, "Emails diferentes não deveriam ser iguais");
    }
}
