using Bookshelf.Application.DTOs;
using MediatR;

namespace Bookshelf.Application.Commands.Books
{
    public record CreateBookCommand(
        string Title,
        string Isbn,
        decimal Price,
        string Genre,
        string Description,
        DateTime PublishedAt,
        Guid AuthorId
    ) : IRequest<BookDto>;
}
