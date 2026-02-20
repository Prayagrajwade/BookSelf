using MongoService.Domain.Entities;

namespace MongoService.Application.Interfaces
{
    public interface IBookDocumentRepository
    {
        Task<BookDocument?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task UpsertAsync(BookDocument document, CancellationToken cancellationToken = default);
        Task MarkDeletedAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<BookDocument>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
