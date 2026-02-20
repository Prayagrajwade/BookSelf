using Bookshelf.Application.DTOs;
using MediatR;

namespace Bookshelf.Application.Queries.Books
{
    public record GetBookPriceHistoryQuery(Guid BookId, int Take = 50) : IRequest<IEnumerable<BookPriceHistoryDto>>;
}
