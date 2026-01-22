using System;
using AutoMapper;
using library_managment.Models.Dtos.Book;

namespace library_managment.Mapping;

public class BookProfile : Profile
{
    public BookProfile()
    {
        CreateMap<Book, ListBookDto>().ReverseMap();
        CreateMap<CreateBookDto, Book>().ReverseMap();
    }
}
