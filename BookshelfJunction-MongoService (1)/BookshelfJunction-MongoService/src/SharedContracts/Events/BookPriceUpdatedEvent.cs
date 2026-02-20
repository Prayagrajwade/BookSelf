namespace SharedContracts.Events
{
    public record BookPriceUpdatedEvent
    {
        public Guid BookId { get; init; }
        public string Title { get; init; } = string.Empty;
        public decimal OldPrice { get; init; }
        public decimal NewPrice { get; init; }
        public decimal ChangePercent { get; init; }
        public DateTime UpdatedAt { get; init; } = DateTime.UtcNow;
    }
}
