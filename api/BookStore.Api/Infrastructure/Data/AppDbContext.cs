using BookStore.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Infrastructure.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var book = modelBuilder.Entity<Book>();

        book.HasKey(b => b.Id);

        book.Property(b => b.Title)
            .IsRequired()
            .HasMaxLength(300);

        book.Property(b => b.Author)
            .IsRequired()
            .HasMaxLength(300);

        book.Property(b => b.OpenLibraryKey)
            .IsRequired()
            .HasMaxLength(100);

        book.Property(b => b.Isbn)
            .HasMaxLength(20);

        book.Property(b => b.CoverUrl)
            .HasMaxLength(500);

        book.Property(b => b.Description)
            .HasMaxLength(4000);

        book.Property(b => b.Genre)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        book.Property(b => b.Price)
            .IsRequired()
            .HasPrecision(18, 2);

        book.Property(b => b.Stock)
            .IsRequired();

        // Duplicate prevention indexes
        book.HasIndex(b => b.OpenLibraryKey)
            .IsUnique();

        book.HasIndex(b => b.Isbn)
            .IsUnique()
            .HasFilter("[Isbn] IS NOT NULL");
    }
}