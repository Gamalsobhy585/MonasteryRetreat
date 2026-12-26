using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MonasteryRetreat.Application.Library;
using MonasteryRetreat.Domain.Entities;
using MonasteryRetreat.Infrastructure.Persistence;
using MonasteryRetreat.Infrastructure.Persistence.Seeders;
using MonasteryRetreat.Infrastructure.Services;

namespace MonasteryRetreat.Tests;

public sealed class LoanServiceTests
{
    [Fact]
    public async Task BorrowReturnAndBorrowAgain()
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

        var library = new LibraryService(context);
        await library.AddAuthorAsync("Author");
        var authorId = (await library.ListAuthorsAsync())[0].Id;
        var categoryId = (await library.ListCategoriesAsync())[0].Id;
        await library.SaveBookAsync(null,
            new BookInput("B1", "Book", authorId, new[] { categoryId }));

        var guest = new Guest { FullName = "Guest", Phone = "01000000000" };
        context.Guests.Add(guest);
        await context.SaveChangesAsync();

        var loans = new LoanService(context);
        await loans.BorrowAsync("B1", guest.Id);
        await Assert.ThrowsAsync<ArgumentException>(() => loans.BorrowAsync("B1", guest.Id));

        var loan = Assert.Single(await loans.ListAsync());
        await loans.ReturnAsync(loan.Id);
        Assert.Empty(await loans.ListAsync());

        await loans.BorrowAsync("B1", guest.Id);
        Assert.Equal(2, (await loans.ListAsync(includeReturned: true)).Count);
    }
}
