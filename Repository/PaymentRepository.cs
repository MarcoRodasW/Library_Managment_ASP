using Microsoft.EntityFrameworkCore;

public class PaymentRepository : IPaymentRepository
{
    private readonly ApplicationDBContext _db;
    private const decimal BASE_COST = 20m;
    private const decimal LATE_FEE_PER_DAY = 2m;

    public PaymentRepository(ApplicationDBContext db)
    {
        _db = db;
    }

    public ICollection<Payment> GetAllPayments()
    {
        return _db.Payments
            .Include(p => p.Loan)
            .OrderByDescending(p => p.Created_at)
            .ToList();
    }

    public Payment? GetPaymentById(int paymentId)
    {
        return _db.Payments
            .Include(p => p.Loan)
            .FirstOrDefault(p => p.Id == paymentId);
    }

    public Payment? GetPaymentByLoanId(int loanId)
    {
        return _db.Payments
            .Include(p => p.Loan)
            .FirstOrDefault(p => p.LoanId == loanId);
    }

    public bool PaymentExistsForLoan(int loanId)
    {
        return _db.Payments.Any(p => p.LoanId == loanId);
    }

    public bool CreatePayment(Payment payment)
    {
        _db.Payments.Add(payment);
        return Save();
    }

    public int CalculateDaysLate(Loan loan)
    {
        var today = DateTime.UtcNow.Date;
        var dueDate = loan.Due_date.Date;

        if (today <= dueDate)
            return 0;

        return (today - dueDate).Days;
    }

    public decimal CalculatePaymentAmount(Loan loan)
    {
        var daysLate = CalculateDaysLate(loan);
        return BASE_COST + (daysLate * LATE_FEE_PER_DAY);
    }

    public bool Save()
    {
        return _db.SaveChanges() >= 0;
    }
}
