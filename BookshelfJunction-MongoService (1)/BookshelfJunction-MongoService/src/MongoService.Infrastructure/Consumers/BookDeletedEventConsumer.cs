using MassTransit;
using Microsoft.Extensions.Logging;
using MongoService.Application.Interfaces;
using SharedContracts.Events;

namespace MongoService.Infrastructure.Consumers
{
    public class BookDeletedEventConsumer : IConsumer<BookDeletedEvent>
    {
        private readonly IBookDocumentRepository _repository;
        private readonly ILogger<BookDeletedEventConsumer> _logger;

        public BookDeletedEventConsumer(
            IBookDocumentRepository repository,
            ILogger<BookDeletedEventConsumer> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<BookDeletedEvent> context)
        {
            var evt = context.Message;
            _logger.LogInformation("Consuming BookDeletedEvent for BookId: {BookId}", evt.BookId);
            await _repository.MarkDeletedAsync(evt.BookId, context.CancellationToken);
            _logger.LogInformation("Book {BookId} marked as deleted in MongoDB.", evt.BookId);
        }
    }
}
