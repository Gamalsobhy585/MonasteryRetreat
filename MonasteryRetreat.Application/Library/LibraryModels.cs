namespace MonasteryRetreat.Application.Library;

public sealed class BookRow
{
    public long Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
    public IReadOnlyList<long> CategoryIds { get; init; } = Array.Empty<long>();
    public string CategoryNames { get; init; } = string.Empty;
}

public sealed record BookCategoryRow(long Id, string Name);

public sealed record BookInput(
    string? Code,
    string? Name,
    string? Author,
    IReadOnlyCollection<long> CategoryIds);
