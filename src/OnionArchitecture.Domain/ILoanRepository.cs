namespace OnionArchitecture.Domain;

public interface ILoanRepository
{
    Task<IReadOnlyList<Loan>> GetByMemberIdAsync(Guid memberId, CancellationToken ct = default);

    Task<IReadOnlyList<Loan>> GetByBookIdAsync(Guid bookId, CancellationToken ct = default);

    Task<Loan?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task AddAsync(Loan loan, CancellationToken ct = default);

    Task UpdateAsync(Loan loan, CancellationToken ct = default);
}
