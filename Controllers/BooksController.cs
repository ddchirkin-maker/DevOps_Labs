using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly AppDataStore _store;

        public BooksController(AppDataStore store)
        {
            _store = store;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Book>> GetAll()
        {
            return Ok(_store.Books);
        }

        [HttpGet("{id}")]
        public ActionResult<Book> GetById(int id)
        {
            var book = _store.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound("Book not found.");
            return Ok(book);
        }

        [HttpPost]
        public ActionResult<Book> Create(Book book)
        {
            book.Id = _store.NextBookId();
            _store.Books.Add(book);
            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, Book updatedBook)
        {
            var book = _store.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound("Book not found.");
            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.Year = updatedBook.Year;
            book.IsBorrowed = updatedBook.IsBorrowed;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var book = _store.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound("Book not found.");
            _store.BorrowRecords.RemoveAll(br => br.BookId == id);
            _store.Books.Remove(book);
            return NoContent();
        }
    }
}