using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.CancellationDTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;

namespace ECommerceWebApplication.Services.Interfaces
{
    public interface ICancellationService
    {
        Task<ApiResponse<CancellationResponseDTO>> RequestCancellationAsync(CancellationRequestDTO cancellationRequestDTO);
        Task<ApiResponse<CancellationResponseDTO>> GetCancellationByID(int id);
        Task<ApiResponse<IEnumerable<CancellationResponseDTO>>> GetAllCancellations();
        Task<ApiResponse<ConfimationDTO>> UpdateCancellationStatusAsync(CancellationUpdateStatusDTO statusUpdate);
    }
}
