using BookManager.Domain.Common;

namespace BookManager.Domain.Rental.ValueObjects;

public sealed class RentalPeriod : ValueObject
{

    public const int DefaultRentalDays = 14;

    public const int ExtensionDays = 7;

    public DateTime StartDate { get; }

    public DateTime DueDate { get; private set; }

    public DateTime? ReturnDate { get; private set; }

    private RentalPeriod(DateTime startDate, DateTime dueDate)
    {
        StartDate = startDate;
        DueDate = dueDate;
    }

    public static RentalPeriod CreateNew()
    {
        var now = DateTime.UtcNow;
        return new RentalPeriod(now, now.AddDays(DefaultRentalDays));
    }

    public static RentalPeriod Create(DateTime startDate, DateTime dueDate, DateTime? returnDate = null)
    {
        if (dueDate <= startDate)
            throw new ArgumentException("Data de vencimento deve ser posterior à data de início");

        var period = new RentalPeriod(startDate, dueDate);
        
        if (returnDate.HasValue)
        {
            period.ReturnDate = returnDate.Value;
        }

        return period;
    }

    public bool IsOverdue() => !ReturnDate.HasValue && DateTime.UtcNow > DueDate;

    public bool IsActive() => !ReturnDate.HasValue;

    public int DaysUntilDue()
    {
        if (ReturnDate.HasValue)
            return 0;

        return (DueDate - DateTime.UtcNow).Days;
    }

    public int DaysOverdue()
    {
        if (!IsOverdue())
            return 0;

        return (DateTime.UtcNow - DueDate).Days;
    }

    public RentalPeriod Extend()
    {
        if (ReturnDate.HasValue)
            throw new InvalidOperationException("Não é possível estender um aluguel já devolvido");

        return new RentalPeriod(StartDate, DueDate.AddDays(ExtensionDays))
        {
            ReturnDate = this.ReturnDate
        };
    }

    public RentalPeriod MarkAsReturned()
    {
        if (ReturnDate.HasValue)
            throw new InvalidOperationException("Aluguel já foi devolvido");

        return new RentalPeriod(StartDate, DueDate)
        {
            ReturnDate = DateTime.UtcNow
        };
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return StartDate;
        yield return DueDate;
        yield return ReturnDate;
    }

    public override string ToString() 
        => ReturnDate.HasValue 
            ? $"{StartDate:dd/MM/yyyy} - {DueDate:dd/MM/yyyy} (Devolvido: {ReturnDate:dd/MM/yyyy})"
            : $"{StartDate:dd/MM/yyyy} - {DueDate:dd/MM/yyyy}";
}
