using BookManager.Domain.Tests;
using BookManager.Domain.Tests.Catalog;
using BookManager.Domain.Tests.Rental;
using BookManager.Domain.Tests.ValueObjects;

Console.WriteLine("╔══════════════════════════════════════════════════╗");
Console.WriteLine("║        BookManager - Domain Tests                ║");
Console.WriteLine("╚══════════════════════════════════════════════════╝");

ValueObjectTests.RunAll();
BookTests.RunAll();
RentalTests.RunAll();

TestRunner.PrintSummary();

Console.WriteLine();
Console.WriteLine("Pressione qualquer tecla para sair...");
