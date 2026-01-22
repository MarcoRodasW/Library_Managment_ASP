public interface ILoanRepository
{
    ICollection<Loan> GetAllLoans();
    Loan? GetLoanById(int loanId);
    ICollection<Loan> GetLoansByClientId(int clientId);
    bool LoanExists(int loanId);
    bool IsBookAvailable(int bookId);
    ICollection<int> GetUnavailableBookIds(IEnumerable<int> bookIds);
    bool CreateLoan(Loan loan);
    bool UpdateLoan(Loan loan);
    bool DeleteLoan(int loanId);
    bool Save();
}
