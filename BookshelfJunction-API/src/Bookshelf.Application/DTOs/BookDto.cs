namespace Bookshelf.Application.DTOs
{
    public record BookDto(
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
        DateTime? UpdatedAt
    );
}
