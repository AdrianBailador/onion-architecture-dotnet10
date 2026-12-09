namespace OnionArchitecture.Domain;

public sealed class Member
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    private Member()
    {
    }

    public Member(Guid id, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));

        Id = id;
        Name = name;
    }
}
