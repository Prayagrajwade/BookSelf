namespace SharedContracts.Events
{
    public record BookCreatedEvent
    {
        public Guid BookId { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Isbn { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public string AuthorName { get; init; } = string.Empty;
        public Guid AuthorId { get; init; }
        public string Genre { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public DateTime PublishedAt { get; init; }
        public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    }
}
