using BookReviewApi.Application;
using BookReviewApi.Domain;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewApi.Controllers
{
    [ApiController]
    [Route("api/v1/books")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        /// <summary>
        /// Gets a paginated list of all books.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var books = await _bookService.GetAllAsync(page, pageSize);
            return Ok(books);
        }

        /// <summary>
        /// Searches books by title or author (partial match).
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string query, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var books = await _bookService.SearchAsync(query, page, pageSize);
            return Ok(books);
        }
    }
}
