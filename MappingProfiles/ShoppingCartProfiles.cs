using AutoMapper;
using ECommerceWebApplication.DTOs.ShoppingCartDTOs;
using ECommerceWebApplication.Models;

namespace ECommerceWebApplication.MappingProfiles
{
    public class ShoppingCartProfiles:Profile
    {
        public ShoppingCartProfiles()
        {
            CreateMap<Cart,CartResponseDTO>().ReverseMap();
            CreateMap<CartItem, CartItemResponseDTO>().ReverseMap();
            CreateMap<CartItem, UpdateCartItemDTO>().ReverseMap();
            CreateMap<CartItem, RemoveCartItemDTO>().ReverseMap();
        }
    }
}
