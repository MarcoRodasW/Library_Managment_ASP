using System;

namespace library_managment.Models.Dtos.Loan;

public class CreateLoanDto
{
    public int ClientId { get; set; }
    public DateTime? Loan_date { get; set; }
    public List<int> BookIds { get; set; } = new List<int>();
}
