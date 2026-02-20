using MassTransit;
using Microsoft.Extensions.Logging;
using MongoService.Application.Interfaces;
using MongoDB.Driver;
using SharedContracts.Events;
using MongoService.Infrastructure.Persistence;

namespace MongoService.Infrastructure.Consumers
{
    public class BookPriceUpdatedEventConsumer : IConsumer<BookPriceUpdatedEvent>
    {
        private readonly IBookDocumentRepository _repository;
        private readonly MongoDbContext _dbContext;
        private readonly ILogger<BookPriceUpdatedEventConsumer> _logger;

        public BookPriceUpdatedEventConsumer(
            IBookDocumentRepository repository,
            MongoDbContext dbContext,
            ILogger<BookPriceUpdatedEventConsumer> logger)
        {
            _repository = repository;
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<BookPriceUpdatedEvent> context)
        {
            var evt = context.Message;
            _logger.LogInformation(
                "Consuming BookPriceUpdatedEvent for BookId: {BookId} | {Old} -> {New}",
                evt.BookId, evt.OldPrice, evt.NewPrice);

            var filter = Builders<Domain.Entities.BookDocument>.Filter.Eq(b => b.Id, evt.BookId);
            var update = Builders<Domain.Entities.BookDocument>.Update
                .Set(b => b.Price, evt.NewPrice)
                .Set(b => b.UpdatedAt, evt.UpdatedAt)
                .Set(b => b.SyncedAt, DateTime.UtcNow);

            await _dbContext.Books.UpdateOneAsync(filter, update, null, context.CancellationToken);
        }
    }
}
