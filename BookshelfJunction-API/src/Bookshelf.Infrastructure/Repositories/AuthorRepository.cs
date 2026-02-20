using Bookshelf.Application.Interfaces;
using Bookshelf.Domain.Entities;
using Bookshelf.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bookshelf.Infrastructure.Repositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly BookshelfDbContext _context;

        public AuthorRepository(BookshelfDbContext context) => _context = context;

        public async Task<Author?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => await _context.Authors.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        public async Task<IEnumerable<Author>> GetAllAsync(CancellationToken cancellationToken = default)
            => await _context.Authors.OrderBy(a => a.LastName).ToListAsync(cancellationToken);

        public async Task AddAsync(Author author, CancellationToken cancellationToken = default)
            => await _context.Authors.AddAsync(author, cancellationToken);

        public void Update(Author author) => _context.Authors.Update(author);

        public void Delete(Author author) => _context.Authors.Remove(author);

        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
            => await _context.Authors.AnyAsync(a => a.Id == id, cancellationToken);
    }
}
