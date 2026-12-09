using Microsoft.EntityFrameworkCore;
using OnionArchitecture.Domain;

namespace OnionArchitecture.Infrastructure;

public sealed class MemberRepository : IMemberRepository
{
    private readonly LibraryDbContext _db;

    public MemberRepository(LibraryDbContext db) => _db = db;

    public Task<Member?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Members.FirstOrDefaultAsync(m => m.Id == id, ct);

    public async Task AddAsync(Member member, CancellationToken ct = default)
    {
        await _db.Members.AddAsync(member, ct);
        await _db.SaveChangesAsync(ct);
    }
}
