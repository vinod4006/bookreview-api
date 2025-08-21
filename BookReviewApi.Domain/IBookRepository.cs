using System.Collections.Generic;
using System.Threading.Tasks;

namespace BookReviewApi.Domain
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync(int page, int pageSize);
        Task<IEnumerable<Book>> SearchAsync(string query, int page, int pageSize);
        Task SeedAsync(IEnumerable<Book> books);
    }
}
