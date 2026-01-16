using BookManager.Domain.Catalog.ValueObjects;
using BookManager.Domain.Identity.ValueObjects;
using BookManager.Domain.Rental.Entities;
using BookManager.Domain.Rental.ValueObjects;

namespace BookManager.Ports.Outbound.Persistence;

public interface IRentalRepository
{

    Task<Rental?> GetByIdAsync(RentalId id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Rental>> GetActiveByMemberIdAsync(
        MemberId memberId, 
        CancellationToken cancellationToken = default);

    Task<int> CountActiveByMemberIdAsync(
        MemberId memberId, 
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Rental>> GetAllByMemberIdAsync(
        MemberId memberId, 
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Rental>> GetActiveByBookIdAsync(
        BookId bookId, 
        CancellationToken cancellationToken = default);

    Task<int> CountActiveByBookIdAsync(
        BookId bookId, 
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Rental>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Rental>> GetPagedAsync(
        int page, 
        int pageSize, 
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Rental>> GetOverdueAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Rental>> GetWithPendingExtensionRequestsAsync(
        CancellationToken cancellationToken = default);

    Task<bool> HasActiveRentalAsync(
        MemberId memberId, 
        BookId bookId, 
        CancellationToken cancellationToken = default);

    Task AddAsync(Rental rental, CancellationToken cancellationToken = default);

    Task UpdateAsync(Rental rental, CancellationToken cancellationToken = default);
}
