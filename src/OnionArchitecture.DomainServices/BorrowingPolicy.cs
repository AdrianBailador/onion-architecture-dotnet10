using OnionArchitecture.Domain;

namespace OnionArchitecture.DomainServices;

public static class BorrowingPolicy
{
    public const int MaxActiveLoans = 3;

    public static BorrowDecision Evaluate(
        Member member,
        Book book,
        IEnumerable<Loan> loansForBook,
        IEnumerable<Loan> loansForMember,
        DateOnly today)
    {
        if (loansForBook.Any(loan => loan.IsActive))
            return BorrowDecision.Denied($"'{book.Title}' is already on loan.");

        var activeMemberLoans = loansForMember.Where(loan => loan.IsActive).ToList();

        if (activeMemberLoans.Any(loan => loan.IsOverdue(today)))
            return BorrowDecision.Denied($"{member.Name} has an overdue loan and cannot borrow more books.");

        if (activeMemberLoans.Count >= MaxActiveLoans)
            return BorrowDecision.Denied($"{member.Name} already has {MaxActiveLoans} active loans.");

        return BorrowDecision.Approved();
    }
}
