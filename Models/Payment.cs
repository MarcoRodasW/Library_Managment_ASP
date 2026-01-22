using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Payment
{
    [Key]
    public int Id { get; set; }

    [Required]
    [Range(0, double.MaxValue)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }
    [Required]
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    public DateTime Created_at { get; set; } = DateTime.UtcNow;
    public int LoanId { get; set; }
    [ForeignKey("LoanId")]
    public required Loan Loan { get; set; }

}