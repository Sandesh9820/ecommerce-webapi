using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;

namespace ECommerceWebApplication.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<ApiResponse<CustomerResponseDTO>> RegisterCustomerAsync(CustomerRegistrationDTO customerdto);
        Task<ApiResponse<LoginResponseDTO>> LoginAsync(LoginDTO logDto);
        Task<ApiResponse<CustomerResponseDTO>> GetCustomerByIDAsync(int Id);
        Task<ApiResponse<CustomerUpdateDTO>> UpdateCustomerAsync(CustomerUpdateDTO customerupdDTO);
        Task<ApiResponse<ConfimationDTO>> DeleteCustomerAsync(int Id);
        Task<ApiResponse<ConfimationDTO>> ChnagePasswordAsync(ChangePasswordDTO chngpass);
    }
}
