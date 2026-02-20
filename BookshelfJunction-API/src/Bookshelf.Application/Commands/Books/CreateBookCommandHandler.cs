using Bookshelf.Application.DTOs;
using Bookshelf.Application.Interfaces;
using Bookshelf.Domain.Entities;
using MediatR;
using SharedContracts.Events;

namespace Bookshelf.Application.Commands.Books
{
    public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, BookDto>
    {
        private readonly IBookRepository _bookRepository;
        private readonly IAuthorRepository _authorRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEventPublisher _eventPublisher;

        public CreateBookCommandHandler(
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

        public async Task<BookDto> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            var author = await _authorRepository.GetByIdAsync(request.AuthorId, cancellationToken)
                ?? throw new KeyNotFoundException($"Author {request.AuthorId} not found.");

            var book = Book.Create(
                request.Title, request.Isbn, request.Price,
                request.Genre, request.Description, request.PublishedAt, request.AuthorId);

            await _bookRepository.AddAsync(book, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _eventPublisher.PublishAsync(new BookCreatedEvent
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
                CreatedAt = book.CreatedAt
            }, cancellationToken);

            return new BookDto(book.Id, book.Title, book.Isbn, book.Price, book.Genre,
                book.Description, book.PublishedAt, author.Id, author.FullName,
                book.CreatedAt, book.UpdatedAt);
        }
    }
}
