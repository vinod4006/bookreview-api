using BookReviewApi.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BookReviewApi.Application
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetAllAsync(int page, int pageSize);
        Task<IEnumerable<Book>> SearchAsync(string query, int page, int pageSize);
        Task SeedAsync(IEnumerable<Book> books);
    }

    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }
        public Task<IEnumerable<Book>> GetAllAsync(int page, int pageSize) => _bookRepository.GetAllAsync(page, pageSize);
        public Task<IEnumerable<Book>> SearchAsync(string query, int page, int pageSize) => _bookRepository.SearchAsync(query, page, pageSize);
        public Task SeedAsync(IEnumerable<Book> books) => _bookRepository.SeedAsync(books);
    }
}
