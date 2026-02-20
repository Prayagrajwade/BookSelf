using Bookshelf.Domain.Entities;

namespace Bookshelf.Application.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(AppUser user);
    }
}
