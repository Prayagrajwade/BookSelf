using Bookshelf.Application.DTOs;
using Bookshelf.Application.Interfaces;
using MediatR;

namespace Bookshelf.Application.Queries.Books
{
    public class GetBookByIdQueryHandler : IRequestHandler<GetBookByIdQuery, BookDto>
    {
        private readonly IBookRepository _bookRepository;

        public GetBookByIdQueryHandler(IBookRepository bookRepository)
            => _bookRepository = bookRepository;

        public async Task<BookDto> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
        {
            var book = await _bookRepository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new KeyNotFoundException($"Book {request.Id} not found.");

            return new BookDto(book.Id, book.Title, book.Isbn, book.Price, book.Genre,
                book.Description, book.PublishedAt, book.AuthorId,
                book.Author?.FullName ?? string.Empty, book.CreatedAt, book.UpdatedAt);
        }
    }
}
