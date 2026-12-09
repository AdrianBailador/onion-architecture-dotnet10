using Microsoft.EntityFrameworkCore;
using OnionArchitecture.Domain;

namespace OnionArchitecture.Infrastructure;

public sealed class LoanRepository : ILoanRepository
{
    private readonly LibraryDbContext _db;

    public LoanRepository(LibraryDbContext db) => _db = db;

    public async Task<IReadOnlyList<Loan>> GetByMemberIdAsync(Guid memberId, CancellationToken ct = default) =>
        await _db.Loans.Where(l => l.MemberId == memberId).ToListAsync(ct);

    public async Task<IReadOnlyList<Loan>> GetByBookIdAsync(Guid bookId, CancellationToken ct = default) =>
        await _db.Loans.Where(l => l.BookId == bookId).ToListAsync(ct);

    public Task<Loan?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Loans.FirstOrDefaultAsync(l => l.Id == id, ct);

    public async Task AddAsync(Loan loan, CancellationToken ct = default)
    {
        await _db.Loans.AddAsync(loan, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Loan loan, CancellationToken ct = default)
    {
        _db.Loans.Update(loan);
        await _db.SaveChangesAsync(ct);
    }
}
