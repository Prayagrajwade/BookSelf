using Bookshelf.Domain.Entities;

namespace Bookshelf.Application.Interfaces
{
    public interface IAuthorRepository
    {
        Task<Author?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Author>> GetAllAsync(CancellationToken cancellationToken = default);
        Task AddAsync(Author author, CancellationToken cancellationToken = default);
        void Update(Author author);
        void Delete(Author author);
        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
