using BookManager.Domain.Identity.Entities;
using BookManager.Domain.Identity.ValueObjects;

namespace BookManager.Ports.Outbound.Persistence;

public interface IMemberRepository
{

    Task<Member?> GetByIdAsync(MemberId id, CancellationToken cancellationToken = default);

    Task<Member?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailAsync(Email email, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Member>> GetAllActiveAsync(CancellationToken cancellationToken = default);

    Task AddAsync(Member member, CancellationToken cancellationToken = default);

    Task UpdateAsync(Member member, CancellationToken cancellationToken = default);
}
