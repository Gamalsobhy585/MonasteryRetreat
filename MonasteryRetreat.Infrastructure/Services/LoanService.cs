using Microsoft.EntityFrameworkCore;
using MonasteryRetreat.Application.Library;
using MonasteryRetreat.Domain.Entities;
using MonasteryRetreat.Infrastructure.Persistence;

namespace MonasteryRetreat.Infrastructure.Services;

public sealed class LoanService : ILoanService
{
    private readonly MonasteryDbContext _context;

    public LoanService(MonasteryDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<BorrowerRow>> FindGuestsAsync(
        string? term,
        CancellationToken cancellationToken = default)
    {
        term = (term ?? string.Empty).Trim();
        if (term.Length == 0)
            return Array.Empty<BorrowerRow>();

        long id = long.TryParse(term, out var parsed) ? parsed : 0;

        return await _context.Guests.AsNoTracking()
            .Where(g => g.Id == id || g.NationalId == term ||
                        g.FullName.Contains(term) || g.Phone.Contains(term))
            .OrderByDescending(g => g.Id == id)
            .ThenBy(g => g.FullName)
            .Take(30)
            .Select(g => new BorrowerRow(g.Id, g.FullName, g.Phone))
            .ToListAsync(cancellationToken);
    }

    public async Task BorrowAsync(
        string? bookCode, long? guestId,
        CancellationToken cancellationToken = default)
    {
        var code = (bookCode ?? string.Empty).Trim();
        if (code.Length == 0) throw new ArgumentException("أدخل كود الكتاب.");
        if (guestId is not long borrowerId) throw new ArgumentException("اختر النزيل.");

        var book = await _context.Books.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Code == code, cancellationToken)
            ?? throw new ArgumentException("لا يوجد كتاب بهذا الكود.");

        if (!await _context.Guests.AnyAsync(x => x.Id == borrowerId, cancellationToken))
            throw new ArgumentException("النزيل غير موجود.");

        if (await _context.BookLoans.AnyAsync(
                x => x.BookId == book.Id && x.ReturnedAt == null, cancellationToken))
            throw new ArgumentException("هذا الكتاب مستعار حاليًا ولم يرجع بعد.");

        try
        {
            _context.BookLoans.Add(new BookLoan
            {
                BookId = book.Id,
                GuestId = borrowerId,
                BorrowedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync(cancellationToken);
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }

    public async Task ReturnAsync(
        long loanId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var loan = await _context.BookLoans
                .SingleAsync(x => x.Id == loanId, cancellationToken);

            if (loan.ReturnedAt is not null)
                throw new ArgumentException("تم إرجاع هذا الكتاب من قبل.");

            loan.ReturnedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }

    public async Task<IReadOnlyList<LoanRow>> ListAsync(
        string? bookCodeSearch = null,
        bool includeReturned = false,
        CancellationToken cancellationToken = default)
    {
        var query = _context.BookLoans.AsNoTracking();

        if (!includeReturned)
            query = query.Where(x => x.ReturnedAt == null);

        var search = (bookCodeSearch ?? string.Empty).Trim();
        if (search.Length > 0)
            query = query.Where(x => x.Book.Code.Contains(search));

        return await query
            .OrderByDescending(x => x.BorrowedAt)
            .Select(x => new LoanRow
            {
                Id = x.Id,
                BookCode = x.Book.Code,
                BookName = x.Book.Name,
                GuestId = x.GuestId,
                GuestName = x.Guest.FullName,
                BorrowedAt = x.BorrowedAt,
                ReturnedAt = x.ReturnedAt
            })
            .ToListAsync(cancellationToken);
    }
}
