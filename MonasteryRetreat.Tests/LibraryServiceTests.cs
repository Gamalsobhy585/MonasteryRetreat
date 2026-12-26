using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MonasteryRetreat.Application.Library;
using MonasteryRetreat.Infrastructure.Persistence;
using MonasteryRetreat.Infrastructure.Persistence.Seeders;
using MonasteryRetreat.Infrastructure.Services;

namespace MonasteryRetreat.Tests;

public sealed class LibraryServiceTests
{
    [Fact]
    public async Task AddEditAndSearchBookWithManyCategories()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MonasteryDbContext>()
            .UseSqlite(connection)
            .UseSnakeCaseNamingConvention()
            .Options;
        await using var context = new MonasteryDbContext(options);
        await context.Database.MigrateAsync();
        await BookCategorySeeder.SeedAsync(context);
        await BookCategorySeeder.SeedAsync(context);

        var service = new LibraryService(context);
        var categories = await service.ListCategoriesAsync();
        Assert.Equal(7, categories.Count);

        await service.AddAuthorAsync("Author");
        var authorId = Assert.Single(await service.ListAuthorsAsync()).Id;

        await service.SaveBookAsync(null, new BookInput(
            "A-1", "Book", authorId, new[] { categories[0].Id, categories[1].Id }));
        var book = Assert.Single((await service.SearchBooksAsync(new BookFilter("A-"))).Rows);
        Assert.Equal(2, book.CategoryIds.Count);

        await service.SaveBookAsync(book.Id, new BookInput(
            "A-2", "Book", authorId, new[] { categories[2].Id }));
        book = Assert.Single((await service.SearchBooksAsync(new BookFilter("A-2"))).Rows);
        Assert.Equal(categories[2].Id, Assert.Single(book.CategoryIds));

        await Assert.ThrowsAsync<ArgumentException>(() => service.SaveBookAsync(
            null, new BookInput("A-2", "Other", authorId, new[] { categories[0].Id })));
        Assert.Empty((await service.SearchBooksAsync(new BookFilter())).Rows);
        Assert.Empty((await service.SearchBooksAsync(new BookFilter("zzz"))).Rows);
    }
}
