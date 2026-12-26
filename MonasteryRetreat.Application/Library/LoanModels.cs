using System.Globalization;

namespace MonasteryRetreat.Application.Library;

public sealed record BorrowerRow(long Id, string Name, string Phone)
{
    public string Label => $"{Id} - {Name} - {Phone}";
}

public sealed class LoanRow
{
    public long Id { get; init; }
    public string BookCode { get; init; } = string.Empty;
    public string BookName { get; init; } = string.Empty;
    public long GuestId { get; init; }
    public string GuestName { get; init; } = string.Empty;
    public DateTime BorrowedAt { get; init; }
    public DateTime? ReturnedAt { get; init; }

    public bool IsOpen => ReturnedAt is null;
    public string BorrowedText => Format(BorrowedAt);
    public string ReturnedText => ReturnedAt is DateTime d ? Format(d) : "لم يرجع";

    private static string Format(DateTime utc) => DateTime
        .SpecifyKind(utc, DateTimeKind.Utc)
        .ToLocalTime()
        .ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
}
