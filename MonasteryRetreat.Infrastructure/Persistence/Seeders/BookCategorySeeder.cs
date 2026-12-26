using Microsoft.EntityFrameworkCore;
using MonasteryRetreat.Domain.Entities;

namespace MonasteryRetreat.Infrastructure.Persistence.Seeders;

public static class BookCategorySeeder
{
    public static async Task SeedAsync(
        MonasteryDbContext context,
        CancellationToken cancellationToken = default)
    {
        var names = new[]
        {
            "كتب روحية",
            "طقس",
            "عقيدة",
            "تاريخ كنيسة",
            "ابائيات",
            "خدمة",
            "سير قديسين"
        };

        var existing = await context.BookCategories
            .Select(x => x.Name)
            .ToListAsync(cancellationToken);

        foreach (var name in names.Except(existing))
            context.BookCategories.Add(new BookCategory { Name = name });

        await context.SaveChangesAsync(cancellationToken);
    }
}
