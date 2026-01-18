using Microsoft.AspNetCore.Mvc;
using BookStoreApi.Models;

namespace BookStoreApi.Controllers
{
    [ApiController]
    [Route("authors")]
    public class AuthorsController : ControllerBase
    {
        private static List<Author> authors = new()
        {
            new Author { Id = 1, Name = "George Orwell" },
            new Author { Id = 2, Name = "Yuval Noah Harari" }
        };

        // GET /authors
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(authors);
        }

        // GET /authors/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var author = authors.FirstOrDefault(a => a.Id == id);
            if (author == null)
                return NotFound();

            return Ok(author);
        }

        // POST /authors
        [HttpPost]
        public IActionResult Create(AuthorRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length < 3)
                return BadRequest("Name must be at least 3 characters");

            int newId = authors.Any() ? authors.Max(a => a.Id) + 1 : 1;

            var author = new Author
            {
                Id = newId,
                Name = request.Name.Trim()
            };

            authors.Add(author);

            return CreatedAtAction(nameof(GetById), new { id = author.Id }, author);
        }

        // DELETE /authors/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var author = authors.FirstOrDefault(a => a.Id == id);
            if (author == null)
                return NotFound();

            authors.Remove(author);
            return NoContent();
        }
    }
}
