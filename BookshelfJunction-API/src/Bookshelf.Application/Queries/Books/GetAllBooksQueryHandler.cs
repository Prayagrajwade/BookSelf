using Bookshelf.Application.DTOs;
using Bookshelf.Application.Interfaces;
using MediatR;

namespace Bookshelf.Application.Queries.Books
{
    public class GetAllBooksQueryHandler : IRequestHandler<GetAllBooksQuery, IEnumerable<BookDto>>
    {
        private readonly IBookRepository _bookRepository;

        public GetAllBooksQueryHandler(IBookRepository bookRepository)
            => _bookRepository = bookRepository;

        public async Task<IEnumerable<BookDto>> Handle(GetAllBooksQuery request, CancellationToken cancellationToken)
        {
            var books = await _bookRepository.GetAllAsync(cancellationToken);
            return books.Select(b => new BookDto(
                b.Id, b.Title, b.Isbn, b.Price, b.Genre, b.Description,
                b.PublishedAt, b.AuthorId, b.Author?.FullName ?? string.Empty,
                b.CreatedAt, b.UpdatedAt));
        }
    }
}
