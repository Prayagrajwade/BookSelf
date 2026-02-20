using Bookshelf.Application.Interfaces;
using Bookshelf.Domain.Entities;
using Bookshelf.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bookshelf.Infrastructure.Repositories
{
    public class BookPriceHistoryRepository : IBookPriceHistoryRepository
    {
        private readonly BookshelfDbContext _context;

        public BookPriceHistoryRepository(BookshelfDbContext context) => _context = context;

        public async Task<IEnumerable<BookPriceHistory>> GetByBookIdAsync(Guid bookId, int take = 50,
            CancellationToken cancellationToken = default)
            => await _context.BookPriceHistories
                .Where(h => h.BookId == bookId)
                .OrderByDescending(h => h.RecordedAt)
                .Take(take)
                .ToListAsync(cancellationToken);

        public async Task AddAsync(BookPriceHistory history, CancellationToken cancellationToken = default)
            => await _context.BookPriceHistories.AddAsync(history, cancellationToken);
    }
}
