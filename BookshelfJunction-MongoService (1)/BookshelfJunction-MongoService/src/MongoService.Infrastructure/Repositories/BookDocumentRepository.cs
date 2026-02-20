using MongoDB.Driver;
using MongoService.Application.Interfaces;
using MongoService.Domain.Entities;
using MongoService.Infrastructure.Persistence;

namespace MongoService.Infrastructure.Repositories
{
    public class BookDocumentRepository : IBookDocumentRepository
    {
        private readonly MongoDbContext _context;

        public BookDocumentRepository(MongoDbContext context) => _context = context;

        public async Task<BookDocument?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var filter = Builders<BookDocument>.Filter.Eq(b => b.Id, id);
            return await _context.Books.Find(filter).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task UpsertAsync(BookDocument document, CancellationToken cancellationToken = default)
        {
            document.SyncedAt = DateTime.UtcNow;
            var filter = Builders<BookDocument>.Filter.Eq(b => b.Id, document.Id);
            var options = new ReplaceOptions { IsUpsert = true };
            await _context.Books.ReplaceOneAsync(filter, document, options, cancellationToken);
        }

        public async Task MarkDeletedAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var filter = Builders<BookDocument>.Filter.Eq(b => b.Id, id);
            var update = Builders<BookDocument>.Update
                .Set(b => b.IsDeleted, true)
                .Set(b => b.SyncedAt, DateTime.UtcNow);
            await _context.Books.UpdateOneAsync(filter, update, null, cancellationToken);
        }

        public async Task<IEnumerable<BookDocument>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var filter = Builders<BookDocument>.Filter.Eq(b => b.IsDeleted, false);
            return await _context.Books.Find(filter)
                .SortByDescending(b => b.CreatedAt)
                .ToListAsync(cancellationToken);
        }
    }
}
