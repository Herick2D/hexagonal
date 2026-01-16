using BookManager.Domain.Catalog.Events;
using BookManager.Domain.Catalog.Exceptions;
using BookManager.Domain.Catalog.ValueObjects;
using BookManager.Domain.Common;
using BookManager.Domain.Enums;

namespace BookManager.Domain.Catalog.Entities;

public sealed class Book : AggregateRoot<BookId>
{
    public Title Title { get; private set; } = null!;
    public Author Author { get; private set; } = null!;
    public ISBN Isbn { get; private set; } = null!;
    public int TotalCopies { get; private set; }
    public int AvailableCopies { get; private set; }
    public BookStatus Status { get; private set; }
    public int RentedCopies => TotalCopies - AvailableCopies;

    private Book() { }

    private Book(
        BookId id,
        Title title,
        Author author,
        ISBN isbn,
        int totalCopies) : base(id)
    {
        Title = title;
        Author = author;
        Isbn = isbn;
        TotalCopies = totalCopies;
        AvailableCopies = totalCopies;
        Status = BookStatus.Active;
    }

    public static Book Register(
        Title title,
        Author author,
        ISBN isbn,
        int totalCopies)
    {
        if (totalCopies < 1)
            throw BookDomainException.InvalidCopiesCount();

        var book = new Book(
            BookId.CreateNew(),
            title,
            author,
            isbn,
            totalCopies);

        book.AddDomainEvent(BookRegisteredEvent.Create(
            book.Id,
            book.Title.Value,
            book.Author.Value,
            book.Isbn.Value,
            book.TotalCopies));

        return book;
    }

    public void UpdateTotalCopies(int newTotalCopies)
    {
        if (newTotalCopies < 0)
            throw BookDomainException.InvalidCopiesCount();

        if (newTotalCopies < RentedCopies)
            throw BookDomainException.CannotReduceBelowRented(RentedCopies);

        var previousTotal = TotalCopies;
        var difference = newTotalCopies - TotalCopies;
        TotalCopies = newTotalCopies;
        AvailableCopies += difference;

        SetUpdatedAt();

        AddDomainEvent(BookCopiesUpdatedEvent.Create(
            Id,
            previousTotal,
            TotalCopies,
            AvailableCopies));
    }

    public bool TryReserveCopy()
    {
        if (!HasAvailableCopies())
            return false;

        AvailableCopies--;
        SetUpdatedAt();
        return true;
    }

    public void ReleaseCopy()
    {
        if (AvailableCopies >= TotalCopies)
            throw new InvalidOperationException("Não é possível liberar mais cópias do que o total");

        AvailableCopies++;
        SetUpdatedAt();
    }

    public bool HasAvailableCopies() => AvailableCopies > 0 && Status == BookStatus.Active;

    public void Remove()
    {
        if (Status == BookStatus.Inactive)
            throw BookDomainException.AlreadyInactive();

        if (RentedCopies > 0)
            throw BookDomainException.CannotRemoveWithActiveRentals(Title.Value);

        Status = BookStatus.Inactive;
        SetUpdatedAt();

        AddDomainEvent(BookRemovedEvent.Create(Id, Title.Value, Isbn.Value));
    }

    public void Reactivate()
    {
        if (Status == BookStatus.Active)
            return;

        Status = BookStatus.Active;
        SetUpdatedAt();
    }
}
