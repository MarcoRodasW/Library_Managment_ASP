using System;
using library_managment.Models.Dtos.Client;
using library_managment.Models.Dtos.LoanDetails;

namespace library_managment.Models.Dtos.Loan;

public class ListLoanDto
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public ListClientDto? Client { get; set; }
    public DateTime Loan_date { get; set; }
    public DateTime Due_date { get; set; }
    public LoanStatus LoanStatus { get; set; }
    public DateTime Created_at { get; set; }
    public ICollection<ListLoanDetailsDto> LoanDetails { get; set; } = new List<ListLoanDetailsDto>();
}
