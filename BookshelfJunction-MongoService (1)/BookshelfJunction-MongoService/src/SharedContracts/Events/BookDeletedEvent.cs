namespace SharedContracts.Events
{
    public record BookDeletedEvent
    {
        public Guid BookId { get; init; }
        public DateTime DeletedAt { get; init; } = DateTime.UtcNow;
    }
}
