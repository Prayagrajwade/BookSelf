using Bookshelf.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bookshelf.Infrastructure.Persistence
{
    public class BookshelfDbContext : DbContext
    {
        public BookshelfDbContext(DbContextOptions<BookshelfDbContext> options) : base(options) { }

        public DbSet<Book> Books => Set<Book>();
        public DbSet<Author> Authors => Set<Author>();
        public DbSet<BookPriceHistory> BookPriceHistories => Set<BookPriceHistory>();
        public DbSet<AppUser> Users => Set<AppUser>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookshelfDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
