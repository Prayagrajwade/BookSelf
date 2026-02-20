namespace Bookshelf.Application.DTOs
{
    public record AuthorDto(
        Guid Id,
        string FirstName,
        string LastName,
        string FullName,
        string Email,
        string Bio,
        DateTime BirthDate,
        DateTime CreatedAt
    );
}
