using Bookshelf.Application.DTOs;
using Bookshelf.Application.Interfaces;
using MediatR;
using SharedContracts.Events;

namespace Bookshelf.Application.Commands.Books
{
    public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand, BookDto>
    {
        private readonly IBookRepository _bookRepository;
        private readonly IAuthorRepository _authorRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEventPublisher _eventPublisher;

        public UpdateBookCommandHandler(
            IBookRepository bookRepository,
            IAuthorRepository authorRepository,
            IUnitOfWork unitOfWork,
            IEventPublisher eventPublisher)
        {
            _bookRepository = bookRepository;
            _authorRepository = authorRepository;
            _unitOfWork = unitOfWork;
            _eventPublisher = eventPublisher;
        }

        public async Task<BookDto> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            var book = await _bookRepository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new KeyNotFoundException($"Book {request.Id} not found.");

            var author = await _authorRepository.GetByIdAsync(book.AuthorId, cancellationToken)
                ?? throw new KeyNotFoundException($"Author {book.AuthorId} not found.");

            book.Update(request.Title, request.Isbn, request.Price, request.Genre,
                request.Description, request.PublishedAt);

            _bookRepository.Update(book);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _eventPublisher.PublishAsync(new BookUpdatedEvent
            {
                BookId = book.Id,
                Title = book.Title,
                Isbn = book.Isbn,
                Price = book.Price,
                AuthorId = author.Id,
                AuthorName = author.FullName,
                Genre = book.Genre,
                Description = book.Description,
                PublishedAt = book.PublishedAt,
                UpdatedAt = book.UpdatedAt ?? DateTime.UtcNow
            }, cancellationToken);

            return new BookDto(book.Id, book.Title, book.Isbn, book.Price, book.Genre,
                book.Description, book.PublishedAt, author.Id, author.FullName,
                book.CreatedAt, book.UpdatedAt);
        }
    }
}
