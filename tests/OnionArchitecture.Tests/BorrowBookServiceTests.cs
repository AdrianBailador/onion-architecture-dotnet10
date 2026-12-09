using Microsoft.EntityFrameworkCore;
using OnionArchitecture.Application;
using OnionArchitecture.Domain;
using OnionArchitecture.Infrastructure;
using Xunit;

namespace OnionArchitecture.Tests;

public class BorrowBookServiceTests
{
    private static LibraryDbContext NewDbContext()
    {
        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new LibraryDbContext(options);
    }

    [Fact]
    public async Task Borrow_creates_a_loan_when_the_policy_approves()
    {
        var db = NewDbContext();
        var books = new BookRepository(db);
        var members = new MemberRepository(db);
        var loans = new LoanRepository(db);
        var today = new DateOnly(2026, 12, 9);

        var book = new Book(Guid.NewGuid(), "Implementing Domain-Driven Design", new Isbn("9780321834577"));
        var member = new Member(Guid.NewGuid(), "Sam Okafor");
        await books.AddAsync(book);
        await members.AddAsync(member);

        var service = new BorrowBookService(books, members, loans, new FakeClock(today));
        var result = await service.BorrowAsync(book.Id, member.Id);

        Assert.True(result.IsAccepted);
        Assert.Equal(today.AddDays(14), result.DueDate);
    }

    [Fact]
    public async Task Borrow_is_rejected_when_the_book_is_already_on_loan()
    {
        var db = NewDbContext();
        var books = new BookRepository(db);
        var members = new MemberRepository(db);
        var loans = new LoanRepository(db);
        var today = new DateOnly(2026, 12, 9);

        var book = new Book(Guid.NewGuid(), "Patterns of Enterprise Application Architecture", new Isbn("9780321127426"));
        var firstMember = new Member(Guid.NewGuid(), "Priya Nair");
        var secondMember = new Member(Guid.NewGuid(), "Priya's Friend");
        await books.AddAsync(book);
        await members.AddAsync(firstMember);
        await members.AddAsync(secondMember);

        var service = new BorrowBookService(books, members, loans, new FakeClock(today));
        await service.BorrowAsync(book.Id, firstMember.Id);

        var secondResult = await service.BorrowAsync(book.Id, secondMember.Id);

        Assert.False(secondResult.IsAccepted);
        Assert.Contains("already on loan", secondResult.RejectionReason);
    }
}
