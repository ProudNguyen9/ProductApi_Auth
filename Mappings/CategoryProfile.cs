using AutoMapper;
using ProductApi_Advanced.DTOs;
using ProductApi_Advanced.Models;

namespace ProductApi_Advanced.Mappings;

public class CategoryProfile : Profile
{
    public CategoryProfile()
    {
        CreateMap<CategoryCreateDto, Category>().ReverseMap();

        CreateMap<CategoryUpdateDto, Category>().ReverseMap();

        CreateMap<Category, CategoryResponseDto>().ReverseMap();
    }
}