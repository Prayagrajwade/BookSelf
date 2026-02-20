namespace Bookshelf.Application.DTOs
{
    public record AuthRequestDto(string Username, string Password);
    public record AuthResponseDto(string Token, string Username, string Email, string Role, DateTime ExpiresAt);
}
