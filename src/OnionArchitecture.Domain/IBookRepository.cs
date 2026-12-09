namespace OnionArchitecture.Domain;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task AddAsync(Book book, CancellationToken ct = default);
}
