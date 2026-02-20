using Bookshelf.Application.DTOs;
using Bookshelf.Application.Interfaces;
using MediatR;

namespace Bookshelf.Application.Queries.Books
{
    public class GetBookPriceHistoryQueryHandler
        : IRequestHandler<GetBookPriceHistoryQuery, IEnumerable<BookPriceHistoryDto>>
    {
        private readonly IBookPriceHistoryRepository _historyRepository;

        public GetBookPriceHistoryQueryHandler(IBookPriceHistoryRepository historyRepository)
            => _historyRepository = historyRepository;

        public async Task<IEnumerable<BookPriceHistoryDto>> Handle(
            GetBookPriceHistoryQuery request, CancellationToken cancellationToken)
        {
            var history = await _historyRepository.GetByBookIdAsync(request.BookId, request.Take, cancellationToken);
            return history.Select(h => new BookPriceHistoryDto(
                h.Id, h.BookId, h.OldPrice, h.NewPrice, h.ChangePercent, h.RecordedAt));
        }
    }
}
