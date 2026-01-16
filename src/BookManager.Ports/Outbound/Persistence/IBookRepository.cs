using BookManager.Domain.Catalog.Entities;
using BookManager.Domain.Catalog.ValueObjects;

namespace BookManager.Ports.Outbound.Persistence;

public interface IBookRepository
{

    Task<Book?> GetByIdAsync(BookId id, CancellationToken cancellationToken = default);

    Task<Book?> GetByIsbnAsync(ISBN isbn, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Book>> GetAllActiveAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Book>> GetPagedAsync(
        int page, 
        int pageSize, 
        CancellationToken cancellationToken = default);

    Task<int> CountActiveAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Book>> SearchByTitleAsync(
        string searchTerm, 
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Book>> SearchByAuthorAsync(
        string searchTerm, 
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByIsbnAsync(ISBN isbn, CancellationToken cancellationToken = default);

    Task AddAsync(Book book, CancellationToken cancellationToken = default);

    Task UpdateAsync(Book book, CancellationToken cancellationToken = default);

    Task DeleteAsync(Book book, CancellationToken cancellationToken = default);
}
