using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookReviewApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Author = table.Column<string>(type: "text", nullable: false),
                    Isbn = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    CoverImageUrl = table.Column<string>(type: "text", nullable: false),
                    Genres = table.Column<string>(type: "text", nullable: false),
                    PublishedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "CoverImageUrl", "Description", "Genres", "Isbn", "PublishedDate", "Title" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "Aria Bennett", "", "A post-apocalyptic tale of survival where silence becomes the ultimate weapon.", "", "978-1-23456-789-0", new DateTime(2025, 3, 14, 16, 0, 0, 0, DateTimeKind.Utc), "The Silent Dawn" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Rahul Menon", "", "A gripping sci-fi novel exploring AI consciousness and the boundaries of immortality.", "", "978-0-98765-432-1", new DateTime(2025, 5, 2, 13, 45, 45, 0, DateTimeKind.Utc), "Code of Eternity" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "Clara Hughes", "", "A murder mystery unraveling secrets hidden within an old university library.", "", "978-1-76543-210-9", new DateTime(2024, 11, 22, 1, 15, 0, 0, DateTimeKind.Utc), "Shadows in the Library" },
                    { new Guid("44444444-4444-4444-4444-444444444444"), "Omar Al-Sayeed", "", "An epic historical fiction set in the Arabian desert during the 12th century.", "", "978-3-45678-901-2", new DateTime(2025, 1, 10, 17, 30, 0, 0, DateTimeKind.Utc), "Winds of the Desert" },
                    { new Guid("55555555-5555-5555-5555-555555555555"), "Sophia Klein", "", "A thrilling journey through mathematics, cryptography, and the pursuit of truth.", "", "978-4-32109-876-5", new DateTime(2025, 7, 28, 14, 50, 30, 0, DateTimeKind.Utc), "The Last Equation" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Books");
        }
    }
}
