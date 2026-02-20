using Bookshelf.Domain.Entities;
using Bookshelf.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using BC = BCrypt.Net.BCrypt;

namespace Bookshelf.API.Extensions
{
    public static class DatabaseSeederExtension
    {
        // 🔵 Helper method to ensure UTC DateTime
        private static DateTime Utc(int year, int month, int day)
            => new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc);

        public static async Task SeedDatabaseAsync(this IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<BookshelfDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            try
            {
                if (await context.Users.AnyAsync(u => u.Username == "admin"))
                {
                    logger.LogInformation("Admin user already exists. Skipping seed.");
                    return;
                }

                var adminUser = AppUser.Create(
                    username: "admin",
                    email: "admin@bookshelf.com",
                    passwordHash: BC.HashPassword("Admin@123"),
                    role: "Admin"
                );

                await context.Users.AddAsync(adminUser);
                await context.SaveChangesAsync();

                logger.LogInformation("✅ Admin user seeded successfully!");
                logger.LogInformation("📧 Username: admin");
                logger.LogInformation("🔑 Password: Admin@123");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "❌ Error seeding database");
            }
        }

        public static async Task SeedSampleDataAsync(this IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<BookshelfDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            try
            {
                if (await context.Books.AnyAsync())
                {
                    logger.LogInformation("Sample data already exists. Skipping seed.");
                    return;
                }

                // 🔵 Authors (UTC fixed)
                var orwell = Author.Create(
                    "George",
                    "Orwell",
                    "george@orwell.com",
                    "English novelist and essayist, best known for his dystopian works.",
                    Utc(1903, 6, 25)
                );

                var tolkien = Author.Create(
                    "J.R.R.",
                    "Tolkien",
                    "jrr@tolkien.com",
                    "English writer and philologist, author of The Lord of the Rings.",
                    Utc(1892, 1, 3)
                );

                var austen = Author.Create(
                    "Jane",
                    "Austen",
                    "jane@austen.com",
                    "English novelist known for her six major novels.",
                    Utc(1775, 12, 16)
                );

                await context.Authors.AddRangeAsync(orwell, tolkien, austen);
                await context.SaveChangesAsync();

                // 🔵 Books (UTC fixed)
                var book1984 = Book.Create(
                    "1984",
                    "9780451524935",
                    15.99m,
                    "Dystopian Fiction",
                    "A dystopian social science fiction novel and cautionary tale about the dangers of totalitarianism.",
                    Utc(1949, 6, 8),
                    orwell.Id
                );

                var animalFarm = Book.Create(
                    "Animal Farm",
                    "9780451526342",
                    12.99m,
                    "Political Satire",
                    "An allegorical novella reflecting events leading up to the Russian Revolution.",
                    Utc(1945, 8, 17),
                    orwell.Id
                );

                var lotr = Book.Create(
                    "The Lord of the Rings",
                    "9780544003415",
                    35.99m,
                    "High Fantasy",
                    "An epic high-fantasy novel set in Middle-earth.",
                    Utc(1954, 7, 29),
                    tolkien.Id
                );

                var hobbit = Book.Create(
                    "The Hobbit",
                    "9780547928227",
                    18.99m,
                    "Fantasy",
                    "A children's fantasy novel about the quest of home-loving Bilbo Baggins.",
                    Utc(1937, 9, 21),
                    tolkien.Id
                );

                var pride = Book.Create(
                    "Pride and Prejudice",
                    "9780141439518",
                    14.99m,
                    "Romance",
                    "A romantic novel of manners charting the emotional development of Elizabeth Bennet.",
                    Utc(1813, 1, 28),
                    austen.Id
                );

                var emma = Book.Create(
                    "Emma",
                    "9780141439587",
                    13.99m,
                    "Romance",
                    "A novel about youthful hubris and romantic misunderstandings.",
                    Utc(1815, 12, 23),
                    austen.Id
                );

                await context.Books.AddRangeAsync(
                    book1984, animalFarm, lotr, hobbit, pride, emma);

                await context.SaveChangesAsync();

                logger.LogInformation("✅ Sample data seeded successfully!");
                logger.LogInformation("📚 Created 3 authors and 6 books");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "❌ Error seeding sample data");
            }
        }
    }
}
