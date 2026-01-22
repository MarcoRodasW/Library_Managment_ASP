public interface IBookRepository
{
    ICollection<Book> GetAllBooks();
    Book? GetBookById(int bookId);
    bool BookExists(int bookId);
    bool BookExists(string title);
    bool CreateBook(Book book);
    bool UpdateBook(Book book);
    bool DeleteBook(int bookId);
    bool Save();
}