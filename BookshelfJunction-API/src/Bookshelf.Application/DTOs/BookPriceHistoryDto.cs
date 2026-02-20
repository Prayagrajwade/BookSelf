namespace Bookshelf.Application.DTOs
{
    public record BookPriceHistoryDto(
        Guid Id,
        Guid BookId,
        decimal OldPrice,
        decimal NewPrice,
        decimal ChangePercent,
        DateTime RecordedAt
    );
}
