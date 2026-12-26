namespace MonasteryRetreat.Application.Library;

public interface ILibraryService
{
    /// <summary>One page of matching books. Returns nothing when the filter is empty.</summary>
    Task<BookPage> SearchBooksAsync(
        BookFilter filter, int page = 1,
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
