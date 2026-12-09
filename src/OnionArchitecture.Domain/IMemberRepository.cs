namespace OnionArchitecture.Domain;

public interface IMemberRepository
{
    Task<Member?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task AddAsync(Member member, CancellationToken ct = default);
}
