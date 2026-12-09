using OnionArchitecture.Domain;
using Xunit;

namespace OnionArchitecture.Tests;

public class LoanTests
{
    private static readonly Guid BookId = Guid.NewGuid();
    private static readonly Guid MemberId = Guid.NewGuid();

    [Fact]
    public void Open_sets_due_date_from_loan_period()
    {
        var borrowedOn = new DateOnly(2026, 12, 1);

        var loan = Loan.Open(BookId, MemberId, borrowedOn, loanPeriodDays: 14);

        Assert.Equal(new DateOnly(2026, 12, 15), loan.DueDate);
        Assert.True(loan.IsActive);
    }

    [Fact]
    public void Loan_due_today_is_not_overdue()
    {
        var dueDate = new DateOnly(2026, 12, 15);
        var loan = Loan.Open(BookId, MemberId, dueDate.AddDays(-14), loanPeriodDays: 14);

        Assert.False(loan.IsOverdue(dueDate));
    }

    [Fact]
    public void Loan_one_day_past_due_is_overdue()
    {
        var dueDate = new DateOnly(2026, 12, 15);
        var loan = Loan.Open(BookId, MemberId, dueDate.AddDays(-14), loanPeriodDays: 14);

        Assert.True(loan.IsOverdue(dueDate.AddDays(1)));
    }

    [Fact]
    public void Return_marks_the_loan_inactive()
    {
        var loan = Loan.Open(BookId, MemberId, new DateOnly(2026, 12, 1), loanPeriodDays: 14);

        loan.Return(new DateOnly(2026, 12, 10));

        Assert.False(loan.IsActive);
        Assert.False(loan.IsOverdue(new DateOnly(2027, 1, 1)));
    }

    [Fact]
    public void Return_throws_when_already_returned()
    {
        var loan = Loan.Open(BookId, MemberId, new DateOnly(2026, 12, 1), loanPeriodDays: 14);
        loan.Return(new DateOnly(2026, 12, 10));

        Assert.Throws<InvalidOperationException>(() => loan.Return(new DateOnly(2026, 12, 11)));
    }

    [Fact]
    public void Return_throws_when_returned_before_it_was_borrowed()
    {
        var loan = Loan.Open(BookId, MemberId, new DateOnly(2026, 12, 10), loanPeriodDays: 14);

        Assert.Throws<ArgumentOutOfRangeException>(() => loan.Return(new DateOnly(2026, 12, 1)));
    }
}
