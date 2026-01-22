using Microsoft.EntityFrameworkCore;

public class BookRepository : IBookRepository
{

    private readonly ApplicationDBContext _db;
    public BookRepository(ApplicationDBContext db)
    {
        _db = db;
    }
    public bool BookExists(int bookId)
    {
        return _db.Books.Any(b => b.Id == bookId);
    }

    public bool BookExists(string title)
    {
        return _db.Books.Any(b => b.Title.ToLower().Trim() == title.ToLower().Trim());
    }

    public bool CreateBook(Book book)
    {
        _db.Books.Add(book);
        return Save();
    }

    public bool DeleteBook(int bookId)
    {
        var book = _db.Books.Find(bookId);
        if (book == null)
        {
            return false;
        }
        _db.Books.Remove(book);
        return Save();
    }

    public ICollection<Book> GetAllBooks()
    {
        return _db.Books
            .Include(b => b.LoanDetails)
                .ThenInclude(ld => ld.Loan)
            .OrderBy(b => b.Title)
            .ToList();
    }

    public Book? GetBookById(int bookId)
    {
        return _db.Books
            .Include(b => b.LoanDetails)
                .ThenInclude(ld => ld.Loan)
            .FirstOrDefault(b => b.Id == bookId);
    }

    public bool Save()
    {
        return _db.SaveChanges() >= 0;
    }

    public bool UpdateBook(Book book)
    {
        _db.Books.Update(book);
        return Save();
    }
}