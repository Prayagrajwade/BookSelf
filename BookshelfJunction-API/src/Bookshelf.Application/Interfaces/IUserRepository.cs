using Bookshelf.Domain.Entities;

namespace Bookshelf.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<AppUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
        Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task AddAsync(AppUser user, CancellationToken cancellationToken = default);
    }
}
