using Bookshelf.Application.Interfaces;
using Bookshelf.Domain.Entities;
using Bookshelf.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bookshelf.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly BookshelfDbContext _context;

        public UserRepository(BookshelfDbContext context) => _context = context;

        public async Task<AppUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
            => await _context.Users.FirstOrDefaultAsync(u => u.Username == username, cancellationToken);

        public async Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
            => await _context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

        public async Task AddAsync(AppUser user, CancellationToken cancellationToken = default)
            => await _context.Users.AddAsync(user, cancellationToken);
    }
}
