using System;
using library_managment.Models.Dtos.Book;

namespace library_managment.Models.Dtos.LoanDetails;

public class ListLoanDetailsDto
{
    public int Id { get; set; }
    public int LoanId { get; set; }
    public int BookId { get; set; }
    public ListBookDto? Book { get; set; }
}
