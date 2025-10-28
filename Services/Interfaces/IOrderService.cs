using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;
using ECommerceWebApplication.DTOs.OrderDTO;

namespace ECommerceWebApplication.Services.Interfaces
{
    public interface IOrderService
    {
        Task<ApiResponse<OrderResponseDTO>> CreateOrderAsync(OrderCreateDTOs orctdto);
        Task<ApiResponse<OrderResponseDTO>> GetOrderByIDAsync(int Id);
        Task<ApiResponse<ConfimationDTO>> UpdateOrderAsync(OrderStatusDTO orderStatus);
        Task<ApiResponse<IEnumerable<OrderResponseDTO>>> GetAllOrderAsync();
        Task<ApiResponse<IEnumerable<OrderResponseDTO>>> GetOrderByCustomerIdAsync(int Id);
    }
}
