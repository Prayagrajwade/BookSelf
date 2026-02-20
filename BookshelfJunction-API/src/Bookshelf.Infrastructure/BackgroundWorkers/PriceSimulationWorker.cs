using Bookshelf.Application.Interfaces;
using Bookshelf.Domain.Entities;
using Bookshelf.Infrastructure.Persistence;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SharedContracts.Events;

namespace Bookshelf.Infrastructure.BackgroundWorkers
{
    public class PriceSimulationWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PriceSimulationWorker> _logger;
        private static readonly Random _random = new();

        public PriceSimulationWorker(IServiceScopeFactory scopeFactory, ILogger<PriceSimulationWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("PriceSimulationWorker started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await SimulatePriceFluctuationAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during price simulation.");
                }

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }

        private async Task SimulatePriceFluctuationAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<BookshelfDbContext>();
            var publishEndpoint = scope.ServiceProvider.GetRequiredService<IPublishEndpoint>();

            var bookIds = await dbContext.Books.Select(b => b.Id).ToListAsync(cancellationToken);
            if (!bookIds.Any())
            {
                _logger.LogDebug("No books available for price simulation.");
                return;
            }

            var randomId = bookIds[_random.Next(bookIds.Count)];
            var book = await dbContext.Books.FindAsync(new object[] { randomId }, cancellationToken);
            if (book is null) return;

            var oldPrice = book.Price;
            var fluctuationPercent = (_random.NextDouble() * 10 + 5) * (_random.Next(2) == 0 ? 1 : -1);
            var newPrice = Math.Round(oldPrice * (1 + (decimal)fluctuationPercent / 100), 2);
            newPrice = Math.Max(newPrice, 0.99m);

            book.UpdatePrice(newPrice);

            var history = BookPriceHistory.Create(book.Id, oldPrice, newPrice);
            await dbContext.BookPriceHistories.AddAsync(history, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            await publishEndpoint.Publish(new BookPriceUpdatedEvent
            {
                BookId = book.Id,
                Title = book.Title,
                OldPrice = oldPrice,
                NewPrice = newPrice,
                ChangePercent = (decimal)fluctuationPercent,
                UpdatedAt = DateTime.UtcNow
            }, cancellationToken);

            _logger.LogInformation(
                "Price simulated for '{Title}': {OldPrice} -> {NewPrice} ({Change:+0.00;-0.00}%)",
                book.Title, oldPrice, newPrice, fluctuationPercent);
        }
    }
}
