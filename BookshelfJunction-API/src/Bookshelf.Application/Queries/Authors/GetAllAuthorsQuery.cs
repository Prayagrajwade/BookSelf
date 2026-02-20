using Bookshelf.Application.DTOs;
using MediatR;

namespace Bookshelf.Application.Queries.Authors
{
    public record GetAllAuthorsQuery : IRequest<IEnumerable<AuthorDto>>;
}
