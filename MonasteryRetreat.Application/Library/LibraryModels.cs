namespace MonasteryRetreat.Application.Library;

public sealed class BookRow
{
    public long Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public long AuthorId { get; init; }
    public string Author { get; init; } = string.Empty;
    public IReadOnlyList<long> CategoryIds { get; init; } = Array.Empty<long>();
    public string CategoryNames { get; init; } = string.Empty;
}

public sealed record BookCategoryRow(long Id, string Name);

public sealed record AuthorRow(long Id, string Name);

public sealed record BookFilter(
    string? Code = null,
    string? Name = null,
    long? AuthorId = null,
    long? CategoryId = null)
{
    public bool IsEmpty =>
        string.IsNullOrWhiteSpace(Code) && string.IsNullOrWhiteSpace(Name) &&
        AuthorId is null && CategoryId is null;
}

public sealed record BookPage(IReadOnlyList<BookRow> Rows, int TotalCount, int Page)
{
    public const int Size = 30;
    public int PageCount => Math.Max(1, (TotalCount + Size - 1) / Size);
}

public sealed record BookInput(
    string? Code,
    string? Name,
    long? AuthorId,
    IReadOnlyCollection<long> CategoryIds);
