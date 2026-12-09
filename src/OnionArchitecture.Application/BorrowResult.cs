namespace OnionArchitecture.Application;

public sealed record BorrowResult
{
    public bool IsAccepted { get; }
    public Guid? LoanId { get; }
    public DateOnly? DueDate { get; }
    public string? RejectionReason { get; }

    private BorrowResult(bool isAccepted, Guid? loanId, DateOnly? dueDate, string? rejectionReason)
    {
        IsAccepted = isAccepted;
        LoanId = loanId;
        DueDate = dueDate;
        RejectionReason = rejectionReason;
    }

    public static BorrowResult Accepted(Guid loanId, DateOnly dueDate) => new(true, loanId, dueDate, null);

    public static BorrowResult Rejected(string reason) => new(false, null, null, reason);
}
