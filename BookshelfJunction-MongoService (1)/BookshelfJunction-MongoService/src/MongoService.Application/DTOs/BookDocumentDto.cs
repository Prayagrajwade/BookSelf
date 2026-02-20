namespace MongoService.Application.DTOs
{
    public record BookDocumentDto(
        Guid Id,
        string Title,
        string Isbn,
        decimal Price,
        string Genre,
        string Description,
        DateTime PublishedAt,
        Guid AuthorId,
        string AuthorName,
        DateTime CreatedAt,
        DateTime? UpdatedAt,
        bool IsDeleted,
        DateTime SyncedAt
    );
}
