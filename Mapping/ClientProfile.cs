using AutoMapper;
using library_managment.Models.Dtos.Client;

public class ClientProfile : Profile
{
    public ClientProfile()
    {
        CreateMap<Client, ListClientDto>().ReverseMap();
        CreateMap<CreateClientDto, Client>().ReverseMap();
    }
}