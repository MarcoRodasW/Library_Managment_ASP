using Microsoft.EntityFrameworkCore;

public class LoanRepository : ILoanRepository
{
    private readonly ApplicationDBContext _db;

    public LoanRepository(ApplicationDBContext db)
    {
        _db = db;
    }

    public bool CreateLoan(Loan loan)
    {
        _db.Loans.Add(loan);
        return Save();
    }

    public bool DeleteLoan(int loanId)
    {
        var loan = _db.Loans.Find(loanId);
        if (loan == null)
        {
            return false;
        }
        _db.Loans.Remove(loan);
        return Save();
    }

    public ICollection<Loan> GetAllLoans()
    {
        return _db.Loans
            .Include(l => l.Client)
            .Include(l => l.LoanDetails)
                .ThenInclude(ld => ld.Book)
            .OrderByDescending(l => l.Created_at)
            .ToList();
    }

    public Loan? GetLoanById(int loanId)
    {
        return _db.Loans
            .Include(l => l.Client)
            .Include(l => l.LoanDetails)
                .ThenInclude(ld => ld.Book)
            .FirstOrDefault(l => l.Id == loanId);
    }

    public ICollection<Loan> GetLoansByClientId(int clientId)
    {
        return _db.Loans
            .Include(l => l.Client)
            .Include(l => l.LoanDetails)
                .ThenInclude(ld => ld.Book)
            .Where(l => l.ClientId == clientId)
            .OrderByDescending(l => l.Created_at)
            .ToList();
    }

    public bool LoanExists(int loanId)
    {
        return _db.Loans.Any(l => l.Id == loanId);
    }

    public bool IsBookAvailable(int bookId)
    {
        // A book is unavailable if it's in an active loan (Pending or Late status)
        return !_db.LoanDetails
            .Any(ld => ld.BookId == bookId && 
                (ld.Loan.LoanStatus == LoanStatus.Pending || ld.Loan.LoanStatus == LoanStatus.Late));
    }

    public ICollection<int> GetUnavailableBookIds(IEnumerable<int> bookIds)
    {
        // Returns the list of book IDs that are currently unavailable
        return _db.LoanDetails
            .Where(ld => bookIds.Contains(ld.BookId) && 
                (ld.Loan.LoanStatus == LoanStatus.Pending || ld.Loan.LoanStatus == LoanStatus.Late))
            .Select(ld => ld.BookId)
            .Distinct()
            .ToList();
    }

    public bool Save()
    {
        return _db.SaveChanges() >= 0;
    }

    public bool UpdateLoan(Loan loan)
    {
        _db.Loans.Update(loan);
        return Save();
    }
}
