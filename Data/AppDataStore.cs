using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    public class AppDataStore
    {
        public List<Book> Books { get; set; } = new();
        public List<Reader> Readers { get; set; } = new();
        public List<BorrowRecord> BorrowRecords { get; set; } = new();

        private int _bookId = 1;
        private int _readerId = 1;
        private int _borrowRecordId = 1;

        public int NextBookId() => _bookId++;
        public int NextReaderId() => _readerId++;
        public int NextBorrowRecordId() => _borrowRecordId++;
    }
}