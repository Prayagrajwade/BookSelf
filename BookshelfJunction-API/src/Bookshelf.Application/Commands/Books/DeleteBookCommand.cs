using MediatR;

namespace Bookshelf.Application.Commands.Books
{
    public record DeleteBookCommand(Guid Id) : IRequest;
}
