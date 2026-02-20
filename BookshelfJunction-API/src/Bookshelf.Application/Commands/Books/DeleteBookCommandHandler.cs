using Bookshelf.Application.Interfaces;
using MediatR;
using SharedContracts.Events;

namespace Bookshelf.Application.Commands.Books
{
    public class DeleteBookCommandHandler : IRequestHandler<DeleteBookCommand>
    {
        private readonly IBookRepository _bookRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEventPublisher _eventPublisher;

        public DeleteBookCommandHandler(
            IBookRepository bookRepository,
            IUnitOfWork unitOfWork,
            IEventPublisher eventPublisher)
        {
            _bookRepository = bookRepository;
            _unitOfWork = unitOfWork;
            _eventPublisher = eventPublisher;
        }

        public async Task Handle(DeleteBookCommand request, CancellationToken cancellationToken)
        {
            var book = await _bookRepository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new KeyNotFoundException($"Book {request.Id} not found.");

            book.MarkDeleted();
            _bookRepository.Update(book);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _eventPublisher.PublishAsync(new BookDeletedEvent
            {
                BookId = book.Id,
                DeletedAt = DateTime.UtcNow
            }, cancellationToken);
        }
    }
}
