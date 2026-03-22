using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReadersController : ControllerBase
    {
        private readonly AppDataStore _store;

        public ReadersController(AppDataStore store)
        {
            _store = store;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Reader>> GetAll()
        {
            return Ok(_store.Readers);
        }

        [HttpGet("{id}")]
        public ActionResult<Reader> GetById(int id)
        {
            var reader = _store.Readers.FirstOrDefault(r => r.Id == id);
            if (reader == null)
                return NotFound("Reader not found.");
            return Ok(reader);
        }

        [HttpPost]
        public ActionResult<Reader> Create(Reader reader)
        {
            reader.Id = _store.NextReaderId();
            _store.Readers.Add(reader);
            return CreatedAtAction(nameof(GetById), new { id = reader.Id }, reader);
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, Reader updatedReader)
        {
            var reader = _store.Readers.FirstOrDefault(r => r.Id == id);
            if (reader == null)
                return NotFound("Reader not found.");
            reader.FirstName = updatedReader.FirstName;
            reader.LastName = updatedReader.LastName;
            reader.Email = updatedReader.Email;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var reader = _store.Readers.FirstOrDefault(r => r.Id == id);
            if (reader == null)
                return NotFound("Reader not found.");
            _store.BorrowRecords.RemoveAll(br => br.ReaderId == id);
            _store.Readers.Remove(reader);
            return NoContent();
        }
    }
}