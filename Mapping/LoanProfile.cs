using AutoMapper;
using library_managment.Models.Dtos.Loan;
using library_managment.Models.Dtos.LoanDetails;

namespace library_managment.Mapping;

public class LoanProfile : Profile
{
    public LoanProfile()
    {
        CreateMap<Loan, ListLoanDto>().ReverseMap();
        CreateMap<CreateLoanDto, Loan>()
            .ForMember(dest => dest.LoanDetails, opt => opt.Ignore());
        
        CreateMap<LoanDetails, ListLoanDetailsDto>().ReverseMap();
        CreateMap<CreateLoanDetailsDto, LoanDetails>();
    }
}
