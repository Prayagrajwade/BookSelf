using MassTransit;
using Microsoft.Extensions.Logging;
using MongoService.Application.Interfaces;
using MongoService.Domain.Entities;
using SharedContracts.Events;

namespace MongoService.Infrastructure.Consumers
{
    public class BookUpdatedEventConsumer : IConsumer<BookUpdatedEvent>
    {
        private readonly IBookDocumentRepository _repository;
        private readonly ILogger<BookUpdatedEventConsumer> _logger;

        public BookUpdatedEventConsumer(
            IBookDocumentRepository repository,
            ILogger<BookUpdatedEventConsumer> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<BookUpdatedEvent> context)
        {
            var evt = context.Message;
            _logger.LogInformation("Consuming BookUpdatedEvent for BookId: {BookId}", evt.BookId);

            var existing = await _repository.GetByIdAsync(evt.BookId, context.CancellationToken);
            var document = existing ?? new BookDocument { Id = evt.BookId };

            document.Title = evt.Title;
            document.Isbn = evt.Isbn;
            document.Price = evt.Price;
            document.Genre = evt.Genre;
            document.Description = evt.Description;
            document.PublishedAt = evt.PublishedAt;
            document.AuthorId = evt.AuthorId;
            document.AuthorName = evt.AuthorName;
            document.UpdatedAt = evt.UpdatedAt;

            await _repository.UpsertAsync(document, context.CancellationToken);
            _logger.LogInformation("Book '{Title}' updated in MongoDB.", evt.Title);
        }
    }
}
