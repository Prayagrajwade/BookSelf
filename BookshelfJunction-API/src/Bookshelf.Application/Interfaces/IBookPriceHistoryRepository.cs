using Bookshelf.Domain.Entities;

namespace Bookshelf.Application.Interfaces
{
    public interface IBookPriceHistoryRepository
    {
        Task<IEnumerable<BookPriceHistory>> GetByBookIdAsync(Guid bookId, int take = 50,
            CancellationToken cancellationToken = default);
        Task AddAsync(BookPriceHistory history, CancellationToken cancellationToken = default);
    }
}
