using Bookshelf.Application.DTOs;
using MediatR;

namespace Bookshelf.Application.Commands.Books
{
    public record UpdateBookCommand(
        Guid Id,
        string Title,
        string Isbn,
        decimal Price,
        string Genre,
        string Description,
        DateTime PublishedAt
    ) : IRequest<BookDto>;
}
