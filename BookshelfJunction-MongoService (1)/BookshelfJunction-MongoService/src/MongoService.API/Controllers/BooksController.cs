using Microsoft.AspNetCore.Mvc;
using MongoService.Application.Interfaces;
using MongoService.Application.DTOs;

namespace MongoService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookDocumentRepository _repository;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IBookDocumentRepository repository, ILogger<BooksController> logger)
        {
            _repository = repository;
            _logger = logger;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Fetching all books from MongoDB");
            var books = await _repository.GetAllAsync(cancellationToken);
            
            var dtos = books.Select(b => new BookDocumentDto(
                b.Id, b.Title, b.Isbn, b.Price, b.Genre, b.Description,
                b.PublishedAt, b.AuthorId, b.AuthorName, b.CreatedAt,
                b.UpdatedAt, b.IsDeleted, b.SyncedAt
            ));

            return Ok(dtos);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Fetching book {BookId} from MongoDB", id);
            var book = await _repository.GetByIdAsync(id, cancellationToken);

            if (book is null)
                return NotFound(new { message = $"Book {id} not found in MongoDB" });

            var dto = new BookDocumentDto(
                book.Id, book.Title, book.Isbn, book.Price, book.Genre, book.Description,
                book.PublishedAt, book.AuthorId, book.AuthorName, book.CreatedAt,
                book.UpdatedAt, book.IsDeleted, book.SyncedAt
            );

            return Ok(dto);
        }

        [HttpGet("sync-status")]
        public async Task<IActionResult> GetSyncStatus(CancellationToken cancellationToken)
        {
            var books = await _repository.GetAllAsync(cancellationToken);
            var booksList = books.ToList();

            if (!booksList.Any())
                return Ok(new { message = "No books synced yet", totalBooks = 0 });

            var lastSync = booksList.Max(b => b.SyncedAt);
            var avgSyncDelay = booksList
                .Where(b => b.UpdatedAt.HasValue)
                .Select(b => (b.SyncedAt - b.UpdatedAt!.Value).TotalSeconds)
                .DefaultIfEmpty(0)
                .Average();

            return Ok(new
            {
                totalBooks = booksList.Count,
                lastSyncedAt = lastSync,
                averageSyncDelaySeconds = Math.Round(avgSyncDelay, 2),
                oldestBook = booksList.OrderBy(b => b.CreatedAt).First().Title,
                newestBook = booksList.OrderByDescending(b => b.CreatedAt).First().Title
            });
        }
    }
}
