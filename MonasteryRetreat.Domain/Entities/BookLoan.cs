namespace MonasteryRetreat.Domain.Entities;

/// <summary>One borrowing of a book by a guest. Open until ReturnedAt is set.</summary>
public sealed class BookLoan
{
    public long Id { get; set; }
    public long BookId { get; set; }
    public Book Book { get; set; } = null!;
    public long GuestId { get; set; }
    public Guest Guest { get; set; } = null!;
    public DateTime BorrowedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReturnedAt { get; set; }
}
