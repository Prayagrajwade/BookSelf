namespace Bookshelf.Domain.Entities
{
    public class Book
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string Isbn { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public string Genre { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public DateTime PublishedAt { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }
        public bool IsDeleted { get; private set; }

        public Guid AuthorId { get; private set; }
        public Author Author { get; private set; } = null!;
        public IReadOnlyCollection<BookPriceHistory> PriceHistory => _priceHistory.AsReadOnly();
        private readonly List<BookPriceHistory> _priceHistory = new();

        private Book() { }

        public static Book Create(string title, string isbn, decimal price, string genre,
            string description, DateTime publishedAt, Guid authorId)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required.", nameof(title));
            if (price < 0) throw new ArgumentException("Price cannot be negative.", nameof(price));

            return new Book
            {
                Id = Guid.NewGuid(),
                Title = title,
                Isbn = isbn,
                Price = price,
                Genre = genre,
                Description = description,
                PublishedAt = publishedAt,
                AuthorId = authorId,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };
        }

        public void Update(string title, string isbn, decimal price, string genre,
            string description, DateTime publishedAt)
        {
            Title = title;
            Isbn = isbn;
            Price = price;
            Genre = genre;
            Description = description;
            PublishedAt = publishedAt;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice < 0) throw new ArgumentException("Price cannot be negative.");
            Price = newPrice;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkDeleted() => IsDeleted = true;
    }
}
