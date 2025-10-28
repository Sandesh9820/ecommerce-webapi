using AutoMapper;
using ECommerceWebApplication.DTOs.OrderDTO;
using ECommerceWebApplication.DTOs.ProductDTOs;
using ECommerceWebApplication.Models;

namespace ECommerceWebApplication.MappingProfiles
{
    public class OrderProfiles:Profile
    {
        public OrderProfiles()
        {
            CreateMap<OrderCreateDTOs, Order>().ReverseMap();
            CreateMap<OrderResponseDTO, Order>().ReverseMap();
            CreateMap<OrderItemCreateDTO, OrderItem>().ReverseMap();
            CreateMap<OrderItemResponseDTO, OrderItem>().ReverseMap();
        }
    }
}
