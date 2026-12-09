using Microsoft.EntityFrameworkCore;
using OnionArchitecture.Application;
using OnionArchitecture.Domain;
using OnionArchitecture.Infrastructure;
using Xunit;

namespace OnionArchitecture.Tests;

public class ReturnBookServiceTests
{
    private static LibraryDbContext NewDbContext()
    {
        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new LibraryDbContext(options);
    }

    [Fact]
    public async Task Return_marks_the_loan_as_inactive_and_frees_the_book()
    {
        var db = NewDbContext();
        var books = new BookRepository(db);
        var members = new MemberRepository(db);
        var loans = new LoanRepository(db);
        var today = new DateOnly(2026, 12, 9);

        var book = new Book(Guid.NewGuid(), "Refactoring", new Isbn("9780134757599"));
        var member = new Member(Guid.NewGuid(), "Jordan Kim");
        await books.AddAsync(book);
        await members.AddAsync(member);

        var borrowService = new BorrowBookService(books, members, loans, new FakeClock(today));
        var borrowResult = await borrowService.BorrowAsync(book.Id, member.Id);

        var returnService = new ReturnBookService(loans, new FakeClock(today.AddDays(5)));
        await returnService.ReturnAsync(borrowResult.LoanId!.Value);

        var returnedLoan = await loans.GetByIdAsync(borrowResult.LoanId!.Value);

        Assert.False(returnedLoan!.IsActive);

        var secondMember = new Member(Guid.NewGuid(), "Taylor Brooks");
        await members.AddAsync(secondMember);
        var secondBorrow = await borrowService.BorrowAsync(book.Id, secondMember.Id);

        Assert.True(secondBorrow.IsAccepted);
    }
}
