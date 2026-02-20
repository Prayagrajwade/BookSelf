using Bookshelf.Application.Interfaces;
using Bookshelf.Domain.Entities;
using Bookshelf.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bookshelf.Infrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly BookshelfDbContext _context;

        public BookRepository(BookshelfDbContext context) => _context = context;

        public async Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => await _context.Books.Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

        public async Task<IEnumerable<Book>> GetAllAsync(CancellationToken cancellationToken = default)
            => await _context.Books.Include(b => b.Author)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync(cancellationToken);

        public async Task<IEnumerable<Book>> GetByAuthorIdAsync(Guid authorId, CancellationToken cancellationToken = default)
            => await _context.Books.Include(b => b.Author)
                .Where(b => b.AuthorId == authorId)
                .ToListAsync(cancellationToken);

        public async Task<Book?> GetByIsbnAsync(string isbn, CancellationToken cancellationToken = default)
            => await _context.Books.Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Isbn == isbn, cancellationToken);

        public async Task AddAsync(Book book, CancellationToken cancellationToken = default)
            => await _context.Books.AddAsync(book, cancellationToken);

        public void Update(Book book) => _context.Books.Update(book);

        public void Delete(Book book) => _context.Books.Remove(book);

        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
            => await _context.Books.AnyAsync(b => b.Id == id, cancellationToken);
    }
}
