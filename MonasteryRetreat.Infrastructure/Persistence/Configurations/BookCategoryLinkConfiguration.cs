using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MonasteryRetreat.Domain.Entities;

namespace MonasteryRetreat.Infrastructure.Persistence.Configurations;

public sealed class BookCategoryLinkConfiguration : IEntityTypeConfiguration<BookCategoryLink>
{
    public void Configure(EntityTypeBuilder<BookCategoryLink> builder)
    {
        builder.ToTable("book_category_links");
        builder.HasKey(x => new { x.BookId, x.CategoryId });
        builder.HasOne(x => x.Book)
            .WithMany(x => x.CategoryLinks)
            .HasForeignKey(x => x.BookId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Category)
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
