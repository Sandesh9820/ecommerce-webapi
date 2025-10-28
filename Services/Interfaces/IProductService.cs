using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;
using ECommerceWebApplication.DTOs.ProductDTOs;

namespace ECommerceWebApplication.Services.Interfaces
{
    public interface IProductService
    {
        Task<ApiResponse<ProductResponseDTO>> GetProductByIDAsync(int id);
        Task<ApiResponse<ProductResponseDTO>> CreateProductAsync(ProductCreateDTO prddto);
        Task<ApiResponse<ProductUpdateDTO>> UpdateProductAsync(ProductUpdateDTO prddto);
        Task<ApiResponse<ConfimationDTO>> DeleteProductAsync(int id);
        Task<ApiResponse<IEnumerable<ProductResponseDTO>>> GetAllProductsAsync();
        Task<ApiResponse<IEnumerable<ProductResponseDTO>>> GetProductsByCategoryAsync(int categoryId);
        Task<ApiResponse<ConfimationDTO>> ChnageProductStatusAsync(ProductStatusUpdateDTO prdstsdto);
    }
}
