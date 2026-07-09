using AutoMapper;
using ProductApi_Advanced.DTOs;
using ProductApi_Advanced.Models;

namespace ProductApi_Advanced.Mappings;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<ProductCreateDto, Product>().ReverseMap();

        CreateMap<ProductUpdateDto, Product>().ReverseMap();

        CreateMap<Product, ProductResponseDto>().ReverseMap();
    }
}