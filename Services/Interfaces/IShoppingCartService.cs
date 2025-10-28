using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;
using ECommerceWebApplication.DTOs.ShoppingCartDTOs;

namespace ECommerceWebApplication.Services.Interfaces
{
    public interface IShoppingCartService
    {
        Task<ApiResponse<CartResponseDTO>> GetCartByCustomerIdAsync(int customerId);
        Task<ApiResponse<CartResponseDTO>> AddToCartAsync(AddToCartDTO addToCartDTO);
        Task<ApiResponse<CartResponseDTO>> UpdateCartItemAsync(UpdateCartItemDTO updateCartItemDTO);
        Task<ApiResponse<CartResponseDTO>> RemoveCartItemAsync(RemoveCartItemDTO removeCartItemDTO);
        Task<ApiResponse<ConfimationDTO>> ClearCartAsync(int customerId);
    }
}
