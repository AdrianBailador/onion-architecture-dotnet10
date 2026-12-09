using OnionArchitecture.Domain;
using OnionArchitecture.DomainServices;
using Xunit;

namespace OnionArchitecture.Tests;

public class BorrowingPolicyTests
{
    private static readonly DateOnly Today = new(2026, 12, 9);

    private static Book NewBook() => new(Guid.NewGuid(), "Domain-Driven Design", new Isbn("9780321125217"));

    private static Member NewMember() => new(Guid.NewGuid(), "Alex Rivera");

    [Fact]
    public void Approves_when_the_book_is_free_and_the_member_has_no_conflicts()
    {
        var decision = BorrowingPolicy.Evaluate(NewMember(), NewBook(), [], [], Today);

        Assert.True(decision.IsApproved);
    }

    [Fact]
    public void Denies_when_the_book_already_has_an_active_loan()
    {
        var book = NewBook();
        var loanForBook = Loan.Open(book.Id, Guid.NewGuid(), Today.AddDays(-1), loanPeriodDays: 14);

        var decision = BorrowingPolicy.Evaluate(NewMember(), book, [loanForBook], [], Today);

        Assert.False(decision.IsApproved);
        Assert.Contains("already on loan", decision.Reason);
    }

    [Fact]
    public void Denies_when_the_member_has_an_overdue_loan()
    {
        var member = NewMember();
        var overdueLoan = Loan.Open(Guid.NewGuid(), member.Id, Today.AddDays(-30), loanPeriodDays: 14);

        var decision = BorrowingPolicy.Evaluate(member, NewBook(), [], [overdueLoan], Today);

        Assert.False(decision.IsApproved);
        Assert.Contains("overdue loan", decision.Reason);
    }

    [Fact]
    public void Denies_when_the_member_already_has_the_maximum_active_loans()
    {
        var member = NewMember();
        var activeLoans = Enumerable.Range(0, BorrowingPolicy.MaxActiveLoans)
            .Select(_ => Loan.Open(Guid.NewGuid(), member.Id, Today, loanPeriodDays: 14))
            .ToList();

        var decision = BorrowingPolicy.Evaluate(member, NewBook(), [], activeLoans, Today);

        Assert.False(decision.IsApproved);
        Assert.Contains($"already has {BorrowingPolicy.MaxActiveLoans}", decision.Reason);
    }

    [Fact]
    public void Evaluate_counts_only_active_loans_not_the_members_full_history()
    {
        var member = NewMember();
        var returnedLoans = Enumerable.Range(0, 5)
            .Select(_ =>
            {
                var loan = Loan.Open(Guid.NewGuid(), member.Id, Today.AddDays(-30), loanPeriodDays: 14);
                loan.Return(Today.AddDays(-20));
                return loan;
            })
            .ToList();

        var decision = BorrowingPolicy.Evaluate(member, NewBook(), [], returnedLoans, Today);

        Assert.True(decision.IsApproved);
    }
}
