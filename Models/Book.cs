using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Book
{
    [Key]
    public int Id { get; set; }
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    [Required]
    [MaxLength(100)]
    public string Author { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    public ICollection<LoanDetails> LoanDetails { get; set; } = new List<LoanDetails>();
    
    [NotMapped]
    public bool IsAvailable => !LoanDetails.Any(ld => 
        ld.Loan.LoanStatus == LoanStatus.Pending || ld.Loan.LoanStatus == LoanStatus.Late);
}