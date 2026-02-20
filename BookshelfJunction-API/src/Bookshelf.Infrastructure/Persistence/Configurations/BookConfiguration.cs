using Bookshelf.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bookshelf.Infrastructure.Persistence.Configurations
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasKey(b => b.Id);
            builder.Property(b => b.Title).IsRequired().HasMaxLength(200);
            builder.Property(b => b.Isbn).IsRequired().HasMaxLength(13);
            builder.Property(b => b.Price).HasColumnType("decimal(18,2)");
            builder.Property(b => b.Genre).HasMaxLength(100);
            builder.Property(b => b.Description).HasMaxLength(2000);
            builder.HasIndex(b => b.Isbn).IsUnique();
            builder.HasQueryFilter(b => !b.IsDeleted);

            builder.HasOne(b => b.Author)
                   .WithMany(a => a.Books)
                   .HasForeignKey(b => b.AuthorId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
