using Microsoft.EntityFrameworkCore;
using OnionArchitecture.Domain;

namespace OnionArchitecture.Infrastructure;

public sealed class BookRepository : IBookRepository
{
    private readonly LibraryDbContext _db;

    public BookRepository(LibraryDbContext db) => _db = db;

    public Task<Book?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Books.FirstOrDefaultAsync(b => b.Id == id, ct);

    public async Task AddAsync(Book book, CancellationToken ct = default)
    {
        await _db.Books.AddAsync(book, ct);
        await _db.SaveChangesAsync(ct);
    }
}
