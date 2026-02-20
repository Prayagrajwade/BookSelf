namespace Bookshelf.Domain.Entities
{
    public class BookPriceHistory
    {
        public Guid Id { get; private set; }
        public Guid BookId { get; private set; }
        public Book Book { get; private set; } = null!;
        public decimal OldPrice { get; private set; }
        public decimal NewPrice { get; private set; }
        public decimal ChangePercent { get; private set; }
        public DateTime RecordedAt { get; private set; }

        private BookPriceHistory() { }

        public static BookPriceHistory Create(Guid bookId, decimal oldPrice, decimal newPrice)
        {
            var changePercent = oldPrice == 0 ? 0 : Math.Round((newPrice - oldPrice) / oldPrice * 100, 2);
            return new BookPriceHistory
            {
                Id = Guid.NewGuid(),
                BookId = bookId,
                OldPrice = oldPrice,
                NewPrice = newPrice,
                ChangePercent = changePercent,
                RecordedAt = DateTime.UtcNow
            };
        }
    }
}
