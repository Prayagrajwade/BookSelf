using MassTransit;
using Microsoft.Extensions.Logging;
using MongoService.Application.Interfaces;
using MongoService.Domain.Entities;
using SharedContracts.Events;

namespace MongoService.Infrastructure.Consumers
{
    public class BookCreatedEventConsumer : IConsumer<BookCreatedEvent>
    {
        private readonly IBookDocumentRepository _repository;
        private readonly ILogger<BookCreatedEventConsumer> _logger;

        public BookCreatedEventConsumer(
            IBookDocumentRepository repository,
            ILogger<BookCreatedEventConsumer> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<BookCreatedEvent> context)
        {
            var evt = context.Message;
            _logger.LogInformation("Consuming BookCreatedEvent for BookId: {BookId}", evt.BookId);

            var document = new BookDocument
            {
                Id = evt.BookId,
                Title = evt.Title,
                Isbn = evt.Isbn,
                Price = evt.Price,
                Genre = evt.Genre,
                Description = evt.Description,
                PublishedAt = evt.PublishedAt,
                AuthorId = evt.AuthorId,
                AuthorName = evt.AuthorName,
                CreatedAt = evt.CreatedAt,
                IsDeleted = false
            };

            await _repository.UpsertAsync(document, context.CancellationToken);
            _logger.LogInformation("Book '{Title}' synced to MongoDB.", evt.Title);
        }
    }
}
