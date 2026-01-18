using Microsoft.AspNetCore.Mvc;
using BookStoreApi.Models;

namespace BookStoreApi.Controllers
{
    [ApiController]
    [Route("books")]
    public class BooksController : ControllerBase
    {
        private static List<Book> Books = new()
        {
            new Book { Id = 1, Title = "Clean Code", Category = "Programming" },
            new Book { Id = 2, Title = "1984", Category = "Novel" }
        };

        private static readonly List<string> AllowedCategories =
            new() { "Programming", "Novel", "Science", "History" };

        // GET /books
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(Books);
        }

        // GET /books/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var book = Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound();

            return Ok(book);
        }

        // GET /books/category/{category}
        [HttpGet("category/{category}")]
        public IActionResult GetByCategory(string category)
        {
            var result = Books
                .Where(b => b.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(result);
        }

        // POST /books (منع تكرار اسم الكتاب)
        [HttpPost]
        public IActionResult Create(BookRequest request)
        {
            if (!AllowedCategories.Contains(request.Category))
                return BadRequest("Invalid category");

            bool titleExists = Books.Any(b =>
                b.Title.Trim().Equals(request.Title.Trim(), StringComparison.OrdinalIgnoreCase));

            if (titleExists)
                return BadRequest("Book title already exists");

            int newId = Books.Any() ? Books.Max(b => b.Id) + 1 : 1;

            var book = new Book
            {
                Id = newId,
                Title = request.Title.Trim(),
                Category = request.Category
            };

            Books.Add(book);

            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }

        // PUT /books/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, BookRequest request)
        {
            var book = Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound();

            if (!AllowedCategories.Contains(request.Category))
                return BadRequest("Invalid category");

            book.Title = request.Title.Trim();
            book.Category = request.Category;

            return NoContent();
        }
    }
}
