namespace OnionArchitecture.DomainServices;

public sealed record BorrowDecision
{
    public bool IsApproved { get; }
    public string? Reason { get; }

    private BorrowDecision(bool isApproved, string? reason)
    {
        IsApproved = isApproved;
        Reason = reason;
    }

    public static BorrowDecision Approved() => new(true, null);

    public static BorrowDecision Denied(string reason) => new(false, reason);
}
