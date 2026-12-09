using Microsoft.EntityFrameworkCore;
using OnionArchitecture.Domain;

namespace OnionArchitecture.Infrastructure;

public sealed class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(book =>
        {
            book.HasKey(b => b.Id);
            book.Property(b => b.Isbn)
                .HasConversion(isbn => isbn.Value, value => new Isbn(value));
        });

        modelBuilder.Entity<Member>(member => member.HasKey(m => m.Id));

        modelBuilder.Entity<Loan>(loan => loan.HasKey(l => l.Id));
    }
}
