namespace MonasteryRetreat.Application.Library;

public interface ILibraryService
{
    /// <summary>All books, or only those whose code contains the search text.</summary>
    Task<IReadOnlyList<BookRow>> ListBooksAsync(
        string? codeSearch = null,
        CancellationToken cancellationToken = default);

    /// <summary>Adds a book when bookId is null, otherwise edits it.</summary>
    Task SaveBookAsync(
        long? bookId, BookInput input,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AuthorRow>> ListAuthorsAsync(
        CancellationToken cancellationToken = default);

    Task AddAuthorAsync(
        string? name,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BookCategoryRow>> ListCategoriesAsync(
        CancellationToken cancellationToken = default);

    Task AddCategoryAsync(
        string? name,
        CancellationToken cancellationToken = default);
}
