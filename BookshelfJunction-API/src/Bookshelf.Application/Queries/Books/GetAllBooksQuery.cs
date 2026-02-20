using Bookshelf.Application.DTOs;
using MediatR;

namespace Bookshelf.Application.Queries.Books
{
    public record GetAllBooksQuery : IRequest<IEnumerable<BookDto>>;
}
