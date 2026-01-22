using AutoMapper;
using library_managment.Models.Dtos.Payment;

namespace library_managment.Mapping;

public class PaymentProfile : Profile
{
    public PaymentProfile()
    {
        CreateMap<Payment, ListPaymentDto>().ReverseMap();
        CreateMap<CreatePaymentDto, Payment>();
    }
}
