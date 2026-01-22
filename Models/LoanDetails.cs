using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class LoanDetails
{
    [Key]
    public int Id { get; set; }
    
    public int LoanId { get; set; }
    [ForeignKey("LoanId")]
    public required Loan Loan { get; set; }
    
    public int BookId { get; set; }
    [ForeignKey("BookId")]
    public required Book Book { get; set; }
}
