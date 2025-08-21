using BookReviewApi.Domain;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BookReviewApi.Infrastructure
{
    public class BookRepository : IBookRepository
    {
        private static readonly ConcurrentDictionary<Guid, Book> _books = new();

        public Task<IEnumerable<Book>> GetAllAsync(int page, int pageSize)
        {
            var books = _books.Values.Skip((page - 1) * pageSize).Take(pageSize);
            return Task.FromResult(books);
        }

        public Task<IEnumerable<Book>> SearchAsync(string query, int page, int pageSize)
        {
            var books = _books.Values
                .Where(b => b.Title.Contains(query, StringComparison.OrdinalIgnoreCase) || b.Author.Contains(query, StringComparison.OrdinalIgnoreCase))
                .Skip((page - 1) * pageSize).Take(pageSize);
            return Task.FromResult(books);
        }

        public Task SeedAsync(IEnumerable<Book> books)
        {
            foreach (var book in books)
            {
                _books[book.Id] = book;
            }
            return Task.CompletedTask;
        }
    }
}
