namespace library_managment.Models.Dtos.Payment;

public class PaymentCalculationDto
{
    public int LoanId { get; set; }
    public decimal BaseCost { get; set; }
    public int DaysLate { get; set; }
    public decimal LateFee { get; set; }
    public decimal TotalAmount { get; set; }
}
