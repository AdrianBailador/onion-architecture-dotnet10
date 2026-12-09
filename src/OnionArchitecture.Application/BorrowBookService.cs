using OnionArchitecture.Domain;
using OnionArchitecture.DomainServices;

namespace OnionArchitecture.Application;

public sealed class BorrowBookService
{
    private const int LoanPeriodDays = 14;

    private readonly IBookRepository _books;
    private readonly IMemberRepository _members;
    private readonly ILoanRepository _loans;
    private readonly IClock _clock;

    public BorrowBookService(IBookRepository books, IMemberRepository members, ILoanRepository loans, IClock clock)
    {
        _books = books;
        _members = members;
        _loans = loans;
        _clock = clock;
    }

    public async Task<BorrowResult> BorrowAsync(Guid bookId, Guid memberId, CancellationToken ct = default)
    {
        var book = await _books.GetByIdAsync(bookId, ct)
            ?? throw new InvalidOperationException($"Book {bookId} was not found.");
        var member = await _members.GetByIdAsync(memberId, ct)
            ?? throw new InvalidOperationException($"Member {memberId} was not found.");

        var loansForBook = await _loans.GetByBookIdAsync(bookId, ct);
        var loansForMember = await _loans.GetByMemberIdAsync(memberId, ct);

        var today = _clock.Today;
        var decision = BorrowingPolicy.Evaluate(member, book, loansForBook, loansForMember, today);

        if (!decision.IsApproved)
            return BorrowResult.Rejected(decision.Reason!);

        var loan = Loan.Open(bookId, memberId, today, LoanPeriodDays);
        await _loans.AddAsync(loan, ct);

        return BorrowResult.Accepted(loan.Id, loan.DueDate);
    }
}
