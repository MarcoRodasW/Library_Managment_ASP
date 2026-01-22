public interface IPaymentRepository
{
    ICollection<Payment> GetAllPayments();
    Payment? GetPaymentById(int paymentId);
    Payment? GetPaymentByLoanId(int loanId);
    bool PaymentExistsForLoan(int loanId);
    bool CreatePayment(Payment payment);
    decimal CalculatePaymentAmount(Loan loan);
    int CalculateDaysLate(Loan loan);
    bool Save();
}
