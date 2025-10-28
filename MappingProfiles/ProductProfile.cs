using AutoMapper;
using ECommerceWebApplication.Models;
using ECommerceWebApplication.DTOs.ProductDTOs;

namespace ECommerceWebApplication.MappingProfiles
{
    public class ProductProfile:Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductResponseDTO, Product>().ReverseMap();
            CreateMap<ProductCreateDTO, Product>().ReverseMap();
            CreateMap<ProductUpdateDTO, Product>().ReverseMap();
            //CreateMap<ProductResponseDTO, ProductUpdateDTO>().ReverseMap();
        }
    }
}
