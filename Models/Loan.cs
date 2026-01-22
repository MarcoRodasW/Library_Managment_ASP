using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Loan
{
    [Key]
    public int Id { get; set; }
    public int ClientId { get; set; }
    [ForeignKey("ClientId")]
    public required Client Client { get; set; }
    public DateTime Loan_date { get; set; } = DateTime.UtcNow;
    public DateTime Due_date { get; set; } = DateTime.UtcNow.AddDays(5);
    public LoanStatus LoanStatus { get; set; } = LoanStatus.Pending;
    public DateTime Created_at { get; set; } = DateTime.UtcNow;
    
    public ICollection<LoanDetails> LoanDetails { get; set; } = new List<LoanDetails>();
}