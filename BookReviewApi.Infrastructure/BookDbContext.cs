using BookReviewApi.Domain;
using Microsoft.EntityFrameworkCore;

namespace BookReviewApi.Infrastructure
{
    public class BookDbContext : DbContext
    {
        public BookDbContext(DbContextOptions<BookDbContext> options) : base(options) { }
        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().HasData(
                new Book {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Title = "The Silent Dawn",
                    Author = "Aria Bennett",
                    Isbn = "978-1-23456-789-0",
                    Description = "A post-apocalyptic tale of survival where silence becomes the ultimate weapon.",
                    CoverImageUrl = "",
                    Genres = "",
                    PublishedDate = DateTime.SpecifyKind(DateTime.Parse("2025-03-14T10:30:00.000Z"), DateTimeKind.Utc)
                },
                new Book {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Title = "Code of Eternity",
                    Author = "Rahul Menon",
                    Isbn = "978-0-98765-432-1",
                    Description = "A gripping sci-fi novel exploring AI consciousness and the boundaries of immortality.",
                    CoverImageUrl = "",
                    Genres = "",
                    PublishedDate = DateTime.SpecifyKind(DateTime.Parse("2025-05-02T08:15:45.000Z"), DateTimeKind.Utc)
                },
                new Book {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Title = "Shadows in the Library",
                    Author = "Clara Hughes",
                    Isbn = "978-1-76543-210-9",
                    Description = "A murder mystery unraveling secrets hidden within an old university library.",
                    CoverImageUrl = "",
                    Genres = "",
                    PublishedDate = DateTime.SpecifyKind(DateTime.Parse("2024-11-21T19:45:00.000Z"), DateTimeKind.Utc)
                },
                new Book {
                    Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    Title = "Winds of the Desert",
                    Author = "Omar Al-Sayeed",
                    Isbn = "978-3-45678-901-2",
                    Description = "An epic historical fiction set in the Arabian desert during the 12th century.",
                    CoverImageUrl = "",
                    Genres = "",
                    PublishedDate = DateTime.SpecifyKind(DateTime.Parse("2025-01-10T12:00:00.000Z"), DateTimeKind.Utc)
                },
                new Book {
                    Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                    Title = "The Last Equation",
                    Author = "Sophia Klein",
                    Isbn = "978-4-32109-876-5",
                    Description = "A thrilling journey through mathematics, cryptography, and the pursuit of truth.",
                    CoverImageUrl = "",
                    Genres = "",
                    PublishedDate = DateTime.SpecifyKind(DateTime.Parse("2025-07-28T09:20:30.000Z"), DateTimeKind.Utc)
                }
            );
        }
    }
}
