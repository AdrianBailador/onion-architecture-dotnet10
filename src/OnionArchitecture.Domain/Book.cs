namespace OnionArchitecture.Domain;

public sealed class Book
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public Isbn Isbn { get; private set; } = null!;

    private Book()
    {
    }

    public Book(Guid id, string title, Isbn isbn)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.", nameof(title));

        Id = id;
        Title = title;
        Isbn = isbn;
    }
}
