using AutoMapper;
using ECommerceWebApplication.Data;
using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.AddressDTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;
using ECommerceWebApplication.Models;
using ECommerceWebApplication.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.EntityFrameworkCore;

namespace ECommerceWebApplication.Services
{
    public class AddressService: IAddressService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        public AddressService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ApiResponse<AddressResponseDTO>> AddressCreateAsync (AddressCreateDTO adddto)
        {
            try
            {
                var customer = await _context.Customers.FindAsync(adddto.CustomerId);
                if (customer == null)
                {
                    return new ApiResponse<AddressResponseDTO>(404, "Customer not found.");
                }
                var address = _mapper.Map<Address>(adddto);
                _context.Addresses.Add(address);
                await _context.SaveChangesAsync();

                return new ApiResponse<AddressResponseDTO>(200, _mapper.Map<AddressResponseDTO>(address));
            }
            catch(Exception ex)
            {
                return new ApiResponse<AddressResponseDTO>(500, $"An error occured while executing the operation : {ex.Message}");
            }
        }

        public async Task<ApiResponse<AddressResponseDTO>> GetAddressbyId(int Id)
        {
            try
            {
                var add = await _context.Addresses.FirstOrDefaultAsync(a => a.ID == Id);
                if (add == null)
                {
                    return new ApiResponse<AddressResponseDTO>(404, "Address not found.");
                }
                var address = _mapper.Map<AddressResponseDTO>(add);
                return new ApiResponse<AddressResponseDTO>(200, address);
            }
            catch (Exception ex)
            {
                return new ApiResponse<AddressResponseDTO>(500, $"An error Occured {ex.Message}.");
            }
        }

        public async Task<ApiResponse<AddressResponseDTO>> UpdateAddress(AddressUpdateDTO addupdtp)
        {
            try
            {
                var address = await _context.Addresses.FirstOrDefaultAsync(a => a.ID == addupdtp.AddressId && a.CustomerId == addupdtp.CustomerId);
                if (address == null)
                {
                    return new ApiResponse<AddressResponseDTO>(404, "Address not found.");
                }
                _mapper.Map(addupdtp, address);
                _context.Addresses.Update(address);
                await _context.SaveChangesAsync();
                return new ApiResponse<AddressResponseDTO>(200, _mapper.Map<AddressResponseDTO>(address));
            }
            catch(Exception ex)
            {
                return new ApiResponse<AddressResponseDTO>(500, $"An error Occured {ex.Message}.");
            }
        }

        public async Task<ApiResponse<ConfimationDTO>> DeleteAddress(int Id)
        {
            try
            {
                var address = await _context.Addresses.FindAsync(Id);
                if (address == null)
                {
                    return new ApiResponse<ConfimationDTO>(404, "Address not found");
                }
                _context.Addresses.Remove(address);
                await _context.SaveChangesAsync();
                return new ApiResponse<ConfimationDTO>(200, "Address deleted successfully.");
            }
            catch (Exception ex)
            {
                return new ApiResponse<ConfimationDTO>(500, $"An error Occured {ex.Message}.");
            }
        }

        public async Task<ApiResponse<IEnumerable<AddressResponseDTO>>> GetAddressByCustomer(int id)
        {
            try
            {
                var cust = await _context.Customers
                    .AsNoTracking()
                    .Include(c => c.Addresses)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (cust == null){
                    return new ApiResponse<IEnumerable<AddressResponseDTO>>(404, "Customer not found.");
                }
                var addresses = cust.Addresses.Where(c => c.CustomerId == id).ToList();
                
                return new ApiResponse<IEnumerable<AddressResponseDTO>>(200, _mapper.Map<List<AddressResponseDTO>>(addresses));
            }
            catch(Exception ex)
            {
                return new ApiResponse<IEnumerable<AddressResponseDTO>>(500, $"An error Occured {ex.Message}.");
            }
        }
    }
}
