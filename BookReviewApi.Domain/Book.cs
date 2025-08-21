namespace BookReviewApi.Domain
{
    public class Book
    {
        public Guid Id { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public required string Isbn { get; set; }
    public required string Description { get; set; }
    public required string CoverImageUrl { get; set; }
    public required string Genres { get; set; }
    public DateTime PublishedDate { get; set; }
    }
}
