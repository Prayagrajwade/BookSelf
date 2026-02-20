using Bookshelf.Application.DTOs;
using MediatR;

namespace Bookshelf.Application.Commands.Authors
{
    public record CreateAuthorCommand(
        string FirstName,
        string LastName,
        string Email,
        string Bio,
        DateTime BirthDate
    ) : IRequest<AuthorDto>;
}
