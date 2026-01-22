namespace library_managment.Models.Dtos.Payment;

public class ListPaymentDto
{
    public int Id { get; set; }
    public int LoanId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public DateTime Created_at { get; set; }
}
