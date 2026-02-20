namespace Bookshelf.Domain.Entities
{
    public class Author
    {
        public Guid Id { get; private set; }
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string Bio { get; private set; } = string.Empty;
        public DateTime BirthDate { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public bool IsDeleted { get; private set; }

        public string FullName => $"{FirstName} {LastName}";
        public IReadOnlyCollection<Book> Books => _books.AsReadOnly();
        private readonly List<Book> _books = new();

        private Author() { }

        public static Author Create(string firstName, string lastName, string email,
            string bio, DateTime birthDate)
        {
            if (string.IsNullOrWhiteSpace(firstName)) throw new ArgumentException("FirstName is required.");
            if (string.IsNullOrWhiteSpace(lastName)) throw new ArgumentException("LastName is required.");

            return new Author
            {
                Id = Guid.NewGuid(),
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Bio = bio,
                BirthDate = birthDate,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };
        }

        public void Update(string firstName, string lastName, string email, string bio, DateTime birthDate)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Bio = bio;
            BirthDate = birthDate;
        }

        public void MarkDeleted() => IsDeleted = true;
    }
}
