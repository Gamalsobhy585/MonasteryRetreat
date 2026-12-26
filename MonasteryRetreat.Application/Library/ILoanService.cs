namespace MonasteryRetreat.Application.Library;

public interface ILoanService
{
    /// <summary>Guests matching an id, national id, name or phone.</summary>
    Task<IReadOnlyList<BorrowerRow>> FindGuestsAsync(
        string? term,
        CancellationToken cancellationToken = default);

    Task BorrowAsync(
        string? bookCode, long? guestId,
        CancellationToken cancellationToken = default);

    Task ReturnAsync(
        long loanId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LoanRow>> ListAsync(
        string? bookCodeSearch = null,
        bool includeReturned = false,
        CancellationToken cancellationToken = default);
}
