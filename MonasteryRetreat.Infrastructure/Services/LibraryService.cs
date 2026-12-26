using Microsoft.EntityFrameworkCore;
using MonasteryRetreat.Application.Library;
using MonasteryRetreat.Domain.Entities;
using MonasteryRetreat.Infrastructure.Persistence;

namespace MonasteryRetreat.Infrastructure.Services;

public sealed class LibraryService : ILibraryService
{
    private readonly MonasteryDbContext _context;

    public LibraryService(MonasteryDbContext context)
    {
        _context = context;
    }

    public async Task<BookPage> SearchBooksAsync(
        BookFilter filter, int page = 1,
        CancellationToken cancellationToken = default)
    {
        if (filter.IsEmpty)
            return new BookPage(Array.Empty<BookRow>(), 0, 1);

        var query = _context.Books.AsNoTracking();

        var code = (filter.Code ?? string.Empty).Trim();
        if (code.Length > 0)
            query = query.Where(x => x.Code.Contains(code));

        var name = (filter.Name ?? string.Empty).Trim();
        if (name.Length > 0)
            query = query.Where(x => x.Name.Contains(name));

        if (filter.AuthorId is long authorId)
            query = query.Where(x => x.AuthorId == authorId);

        if (filter.CategoryId is long categoryId)
            query = query.Where(x => x.CategoryLinks.Any(l => l.CategoryId == categoryId));

        var total = await query.CountAsync(cancellationToken);
        page = Math.Clamp(page, 1, new BookPage(Array.Empty<BookRow>(), total, 1).PageCount);

        var books = await query
            .Include(x => x.Author)
            .Include(x => x.CategoryLinks)
            .ThenInclude(x => x.Category)
            .OrderBy(x => x.Code)
            .Skip((page - 1) * BookPage.Size)
            .Take(BookPage.Size)
            .ToListAsync(cancellationToken);

        var rows = books.Select(x => new BookRow
        {
            Id = x.Id,
            Code = x.Code,
            Name = x.Name,
            AuthorId = x.AuthorId,
            Author = x.Author.Name,
            CategoryIds = x.CategoryLinks.Select(l => l.CategoryId).ToList(),
            CategoryNames = string.Join("، ",
                x.CategoryLinks.OrderBy(l => l.CategoryId).Select(l => l.Category.Name))
        }).ToList();

        return new BookPage(rows, total, page);
    }

    public async Task SaveBookAsync(
        long? bookId, BookInput input,
        CancellationToken cancellationToken = default)
    {
        var code = (input.Code ?? string.Empty).Trim();
        var name = (input.Name ?? string.Empty).Trim();
        var categoryIds = input.CategoryIds.Distinct().ToList();

        if (code.Length == 0) throw new ArgumentException("أدخل كود الكتاب.");
        if (name.Length == 0) throw new ArgumentException("أدخل اسم الكتاب.");
        if (input.AuthorId is not long authorId)
            throw new ArgumentException("اختر المؤلف.");
        if (code.Length > 50) throw new ArgumentException("كود الكتاب طويل جدًا.");
        if (name.Length > 300)
            throw new ArgumentException("اسم الكتاب طويل جدًا.");
        if (categoryIds.Count == 0)
            throw new ArgumentException("اختر تصنيفًا واحدًا على الأقل.");

        if (await _context.Books.AnyAsync(
                x => x.Code == code && x.Id != (bookId ?? 0), cancellationToken))
            throw new ArgumentException("كود الكتاب مستخدم لكتاب آخر.");

        try
        {
            var now = DateTime.UtcNow;
            Book book;
            if (bookId is null)
            {
                book = new Book { CreatedAt = now };
                _context.Books.Add(book);
            }
            else
            {
                book = await _context.Books
                    .Include(x => x.CategoryLinks)
                    .SingleAsync(x => x.Id == bookId, cancellationToken);
            }

            book.Code = code;
            book.Name = name;
            book.AuthorId = authorId;
            book.UpdatedAt = now;

            book.CategoryLinks.RemoveAll(l => !categoryIds.Contains(l.CategoryId));
            foreach (var id in categoryIds)
            {
                if (book.CategoryLinks.All(l => l.CategoryId != id))
                    book.CategoryLinks.Add(new BookCategoryLink { CategoryId = id });
            }

            await _context.SaveChangesAsync(cancellationToken);
        }
        finally
        {
            // The context is shared by all pages, so do not keep books tracked.
            _context.ChangeTracker.Clear();
        }
    }

    public async Task<IReadOnlyList<AuthorRow>> ListAuthorsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Authors.AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new AuthorRow(x.Id, x.Name))
            .ToListAsync(cancellationToken);
    }

    public async Task AddAuthorAsync(
        string? name,
        CancellationToken cancellationToken = default)
    {
        name = (name ?? string.Empty).Trim();

        if (name.Length == 0) throw new ArgumentException("أدخل اسم المؤلف.");
        if (name.Length > 200) throw new ArgumentException("اسم المؤلف طويل جدًا.");

        if (await _context.Authors.AnyAsync(x => x.Name == name, cancellationToken))
            throw new ArgumentException("هذا المؤلف موجود بالفعل.");

        try
        {
            _context.Authors.Add(new Author { Name = name });
            await _context.SaveChangesAsync(cancellationToken);
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }

    public async Task<IReadOnlyList<BookCategoryRow>> ListCategoriesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.BookCategories.AsNoTracking()
            .OrderBy(x => x.Id)
            .Select(x => new BookCategoryRow(x.Id, x.Name))
            .ToListAsync(cancellationToken);
    }

    public async Task AddCategoryAsync(
        string? name,
        CancellationToken cancellationToken = default)
    {
        name = (name ?? string.Empty).Trim();

        if (name.Length == 0) throw new ArgumentException("أدخل اسم التصنيف.");
        if (name.Length > 100) throw new ArgumentException("اسم التصنيف طويل جدًا.");

        if (await _context.BookCategories.AnyAsync(x => x.Name == name, cancellationToken))
            throw new ArgumentException("هذا التصنيف موجود بالفعل.");

        try
        {
            _context.BookCategories.Add(new BookCategory { Name = name });
            await _context.SaveChangesAsync(cancellationToken);
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }
}
