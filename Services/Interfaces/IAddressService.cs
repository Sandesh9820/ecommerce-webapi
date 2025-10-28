using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.AddressDTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;

namespace ECommerceWebApplication.Services.Interfaces
{
    public interface IAddressService
    {
        Task<ApiResponse<AddressResponseDTO>> AddressCreateAsync(AddressCreateDTO adddto);
        Task<ApiResponse<AddressResponseDTO>> GetAddressbyId(int Id);
        Task<ApiResponse<AddressResponseDTO>> UpdateAddress(AddressUpdateDTO addupdtp);
        Task<ApiResponse<ConfimationDTO>> DeleteAddress(int Id);
        Task<ApiResponse<IEnumerable<AddressResponseDTO>>> GetAddressByCustomer(int id);

    }
}
