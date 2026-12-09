namespace OnionArchitecture.Domain;

public sealed class Loan
{
    public Guid Id { get; private set; }
    public Guid BookId { get; private set; }
    public Guid MemberId { get; private set; }
    public DateOnly BorrowedOn { get; private set; }
    public DateOnly DueDate { get; private set; }
    public DateOnly? ReturnedOn { get; private set; }

    private Loan()
    {
    }

    public static Loan Open(Guid bookId, Guid memberId, DateOnly borrowedOn, int loanPeriodDays)
    {
        if (loanPeriodDays <= 0)
            throw new ArgumentOutOfRangeException(nameof(loanPeriodDays), "Loan period must be positive.");

        return new Loan
        {
            Id = Guid.NewGuid(),
            BookId = bookId,
            MemberId = memberId,
            BorrowedOn = borrowedOn,
            DueDate = borrowedOn.AddDays(loanPeriodDays),
            ReturnedOn = null,
        };
    }

    public bool IsActive => ReturnedOn is null;

    public bool IsOverdue(DateOnly today) => IsActive && today > DueDate;

    public void Return(DateOnly returnedOn)
    {
        if (!IsActive)
            throw new InvalidOperationException("Loan has already been returned.");

        if (returnedOn < BorrowedOn)
            throw new ArgumentOutOfRangeException(nameof(returnedOn), "Cannot return a book before it was borrowed.");

        ReturnedOn = returnedOn;
    }
}
