using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BorrowRecordsController : ControllerBase
    {
        private readonly AppDataStore _store;

        public BorrowRecordsController(AppDataStore store)
        {
            _store = store;
        }

        [HttpGet]
        public ActionResult<IEnumerable<BorrowRecord>> GetAll()
        {
            return Ok(_store.BorrowRecords);
        }

        [HttpGet("{id}")]
        public ActionResult<BorrowRecord> GetById(int id)
        {
            var record = _store.BorrowRecords.FirstOrDefault(r => r.Id == id);
            if (record == null)
                return NotFound("Borrow record not found.");
            return Ok(record);
        }

        [HttpPost]
        public ActionResult<BorrowRecord> Create(BorrowRecord record)
        {
            var book = _store.Books.FirstOrDefault(b => b.Id == record.BookId);
            if (book == null)
                return NotFound("Book not found.");
            var reader = _store.Readers.FirstOrDefault(r => r.Id == record.ReaderId);
            if (reader == null)
                return NotFound("Reader not found.");
            if (book.IsBorrowed)
                return BadRequest("Book is already borrowed.");

            record.Id = _store.NextBorrowRecordId();
            record.BorrowDate = DateTime.UtcNow;
            record.ReturnDate = null;
            _store.BorrowRecords.Add(record);
            book.IsBorrowed = true;
            return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
        }

        [HttpPut("{id}/return")]
        public ActionResult ReturnBook(int id)
        {
            var record = _store.BorrowRecords.FirstOrDefault(r => r.Id == id);
            if (record == null)
                return NotFound("Borrow record not found.");
            if (record.ReturnDate != null)
                return BadRequest("Book has already been returned.");
            var book = _store.Books.FirstOrDefault(b => b.Id == record.BookId);
            if (book == null)
                return NotFound("Book not found.");
            record.ReturnDate = DateTime.UtcNow;
            book.IsBorrowed = false;
            return NoContent();
        }
    }
}