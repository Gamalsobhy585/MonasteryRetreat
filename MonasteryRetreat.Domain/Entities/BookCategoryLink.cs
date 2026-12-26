namespace MonasteryRetreat.Domain.Entities;

/// <summary>Joins a book to one of its categories.</summary>
public sealed class BookCategoryLink
{
    public long BookId { get; set; }
    public long CategoryId { get; set; }
    public Book Book { get; set; } = null!;
    public BookCategory Category { get; set; } = null!;
}
