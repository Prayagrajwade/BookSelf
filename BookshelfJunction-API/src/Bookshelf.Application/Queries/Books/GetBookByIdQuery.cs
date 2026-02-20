using Bookshelf.Application.DTOs;
using MediatR;

namespace Bookshelf.Application.Queries.Books
{
    public record GetBookByIdQuery(Guid Id) : IRequest<BookDto>;
}
