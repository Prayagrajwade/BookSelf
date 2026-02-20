using Bookshelf.Domain.Entities;

namespace Bookshelf.Application.Interfaces
{
    public interface IBookRepository
    {
        Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Book>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<Book>> GetByAuthorIdAsync(Guid authorId, CancellationToken cancellationToken = default);
        Task<Book?> GetByIsbnAsync(string isbn, CancellationToken cancellationToken = default);
        Task AddAsync(Book book, CancellationToken cancellationToken = default);
        void Update(Book book);
        void Delete(Book book);
        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
