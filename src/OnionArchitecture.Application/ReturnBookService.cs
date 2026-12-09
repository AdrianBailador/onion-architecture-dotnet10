using OnionArchitecture.Domain;

namespace OnionArchitecture.Application;

public sealed class ReturnBookService
{
    private readonly ILoanRepository _loans;
    private readonly IClock _clock;

    public ReturnBookService(ILoanRepository loans, IClock clock)
    {
        _loans = loans;
        _clock = clock;
    }

    public async Task ReturnAsync(Guid loanId, CancellationToken ct = default)
    {
        var loan = await _loans.GetByIdAsync(loanId, ct)
            ?? throw new InvalidOperationException($"Loan {loanId} was not found.");

        loan.Return(_clock.Today);
        await _loans.UpdateAsync(loan, ct);
    }
}
