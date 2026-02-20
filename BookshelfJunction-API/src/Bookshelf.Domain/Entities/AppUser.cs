namespace Bookshelf.Domain.Entities
{
    public class AppUser
    {
        public Guid Id { get; private set; }
        public string Username { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public string Role { get; private set; } = "Admin";
        public DateTime CreatedAt { get; private set; }

        private AppUser() { }

        public static AppUser Create(string username, string email, string passwordHash, string role = "Admin")
        {
            return new AppUser
            {
                Id = Guid.NewGuid(),
                Username = username,
                Email = email,
                PasswordHash = passwordHash,
                Role = role,
                CreatedAt = DateTime.UtcNow
            };
        }

        public void UpdatePasswordHash(string newHash) => PasswordHash = newHash;
    }
}
