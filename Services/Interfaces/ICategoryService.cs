using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.CategoryDTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;
using Microsoft.AspNetCore.Mvc.ApiExplorer;

namespace ECommerceWebApplication.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<ApiResponse<CategoryResponseDTO>> CreateCategoryAsync(CategoryCreateDTO createdto);
        Task<ApiResponse<CategoryResponseDTO>> GetCategoryByIDAsync(int id);
        Task<ApiResponse<CategoryUpdateDTO>> CategoryUpdateAsync(CategoryUpdateDTO catdto);
        Task<ApiResponse<ConfimationDTO>> DeleteCategoryByIdAsync(int Id);
        Task<ApiResponse<IEnumerable<CategoryResponseDTO>>> GetAllCategory();

    }
}
