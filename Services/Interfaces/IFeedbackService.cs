using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;
using ECommerceWebApplication.DTOs.FeedbackDTOs;

namespace ECommerceWebApplication.Services.Interfaces
{
    public interface IFeedbackService
    {
        Task<ApiResponse<FeedbackResponseDTO>> CreateFeedbackAsync(CreateFeedbackDTO crtFdDto);
        Task<ApiResponse<ProductFeedbackResponseDTO>> GetFeedbackForProductAsync(int prdid);
        Task<ApiResponse<List<FeedbackResponseDTO>>> GetAllFeedbackAsync();
        Task<ApiResponse<FeedbackResponseDTO>> UpdateFeedbackAsync(FeedbackUpdateDTO feedbackUpdateDTO);
        Task<ApiResponse<ConfimationDTO>> DeleteFeedbackAsync(FeedbackDeleteDTO feedbackDeleteDTO);
    }
}
