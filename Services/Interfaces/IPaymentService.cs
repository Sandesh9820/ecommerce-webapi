using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;
using ECommerceWebApplication.DTOs.PaymentDTOs;

namespace ECommerceWebApplication.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<ApiResponse<PaymentResponseDTO>> ProcessPaymentAsync(PaymentRequestDTO paymentRequest);
        Task<ApiResponse<PaymentResponseDTO>> GetPaymentByIdAsync(int paymentId);
        Task<ApiResponse<PaymentResponseDTO>> GetPaymentByOrderIdAsync(int orderId);
        Task<ApiResponse<ConfimationDTO>> UpdatePaymentStatusAsync(PaymentStatusUpdateDTO statusUpdate);
        Task<ApiResponse<ConfimationDTO>> CompleteCODPaymentAsync(CODPaymentUpdateDTO codPaymentUpdateDTO);
    }
}
