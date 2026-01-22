using System;
using System.ComponentModel.DataAnnotations;

namespace library_managment.Models.Dtos.LoanDetails;

public class CreateLoanDetailsDto
{
    [Required]
    public int LoanId { get; set; }
    [Required]
    public int BookId { get; set; }
}
