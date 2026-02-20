using Bookshelf.Application.Interfaces;

namespace Bookshelf.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly BookshelfDbContext _context;

        public UnitOfWork(BookshelfDbContext context) => _context = context;

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => await _context.SaveChangesAsync(cancellationToken);
    }
}
