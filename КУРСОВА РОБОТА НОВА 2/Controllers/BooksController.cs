using Microsoft.AspNetCore.Mvc;
using КУРСОВА_РОБОТА_НОВА_2.Models;
using КУРСОВА_РОБОТА_НОВА_2.Storage;
using КУРСОВА_РОБОТА_НОВА_2.Services;
using System.Threading.Tasks;
using System.Linq;

namespace КУРСОВА_РОБОТА_НОВА_2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly LibraryStorageService _storageService;
        private readonly GoogleBooksService _googleService;

        public BooksController(LibraryStorageService storageService, GoogleBooksService googleService)
        {
            _storageService = storageService;
            _googleService = googleService;
        }

        // 1. Пошук книг через Google API (GET /api/Books/search?query=назва)
        [HttpGet("search")]
        public async Task<IActionResult> Search(string query)
        {
            var result = await _googleService.SearchBooksAsync(query);
            return Ok(result);
        }

        // 2. Отримати всю бібліотеку (GET /api/Books/library)
        [HttpGet("library")]
        public async Task<IActionResult> GetSavedBooks()
        {
            var books = await _storageService.GetAllBooksAsync();
            return Ok(books);
        }

        // 3. Отримати конкретну книгу (GET /api/Books/library/{id})
        [HttpGet("library/{id}")]
        public async Task<IActionResult> GetSavedBookById(string id)
        {
            var books = await _storageService.GetAllBooksAsync();
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound($"Книгу з ID {id} не знайдено");
            return Ok(book);
        }

        // 4. Зберегти нову книгу (POST /api/Books/library)
        [HttpPost("library")]
        public async Task<IActionResult> SaveBookToLibrary([FromBody] UserBook? newBook)
        {
            if (newBook == null || string.IsNullOrWhiteSpace(newBook.Title))
                return BadRequest("Неправильні дані книги");

            await _storageService.SaveBookAsync(newBook);
            return CreatedAtAction(nameof(GetSavedBookById), new { id = newBook.Id }, newBook);
        }

        // 5. Оновити статус/рейтинг книги (PUT /api/Books/library/{id})
        [HttpPut("library/{id}")]
        public async Task<IActionResult> UpdateBookStatus(string id, [FromBody] UserBook updatedBook)
        {
            var books = await _storageService.GetAllBooksAsync();
            var existingBook = books.FirstOrDefault(b => b.Id == id);

            if (existingBook == null) return NotFound($"Книгу з ID {id} не знайдено");

            existingBook.Status = updatedBook.Status;
            existingBook.Rating = updatedBook.Rating;
            existingBook.Comment = updatedBook.Comment;

            await _storageService.UpdateBookAsync(existingBook);
            return NoContent();
        }

        // 6. Видалити книгу (DELETE /api/Books/library/{id})
        [HttpDelete("library/{id}")]
        public async Task<IActionResult> DeleteBookFromLibrary(string id)
        {
            var books = await _storageService.GetAllBooksAsync();
            var bookToRemove = books.FirstOrDefault(b => b.Id == id);

            if (bookToRemove == null) return NotFound($"Книгу з ID {id} не знайдено");

            await _storageService.DeleteBookAsync(id);
            return NoContent();
        }
    }
}



