using Bookshelf.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bookshelf.Infrastructure.Persistence.Configurations
{
    public class BookPriceHistoryConfiguration : IEntityTypeConfiguration<BookPriceHistory>
    {
        public void Configure(EntityTypeBuilder<BookPriceHistory> builder)
        {
            builder.HasKey(h => h.Id);
            builder.Property(h => h.OldPrice).HasColumnType("decimal(18,2)");
            builder.Property(h => h.NewPrice).HasColumnType("decimal(18,2)");
            builder.Property(h => h.ChangePercent).HasColumnType("decimal(10,4)");

            builder.HasOne(h => h.Book)
                   .WithMany(b => b.PriceHistory)
                   .HasForeignKey(h => h.BookId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
