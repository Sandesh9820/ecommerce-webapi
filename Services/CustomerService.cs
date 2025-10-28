using ECommerceWebApplication.Data;
using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;
using ECommerceWebApplication.Models;
using ECommerceWebApplication.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
//using Microsoft.AspNetCore.Mvc;

namespace ECommerceWebApplication.Services
{
    public class CustomerService: ICustomerService
    {
        private readonly ApplicationDbContext _context;

        public CustomerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<CustomerResponseDTO>> RegisterCustomerAsync(CustomerRegistrationDTO customerdto)
        {
            try
            {
                if (await _context.Customers.AnyAsync(c => c.Email.ToLower() == customerdto.Email.ToLower()))
                {
                    return new ApiResponse<CustomerResponseDTO>(400, "Email already in use.");
                }
                var customerReg = new Customer
                {
                    Email = customerdto.Email,
                    FirstName = customerdto.FirstName,
                    LastName = customerdto.LastName,
                    IsActive = true,
                    PhoneNumber = customerdto.PhoneNumber,
                    DateOfBirth = customerdto.DateOfBirth,

                    Password = BCrypt.Net.BCrypt.HashPassword(customerdto.Password)
                };

                await _context.Customers.AddAsync(customerReg);
                await _context.SaveChangesAsync();

                var customerResponse = new CustomerResponseDTO
                {
                    Id = customerReg.Id,
                    FirstName = customerReg.FirstName,
                    LastName = customerReg.LastName,
                    Email = customerReg.Email,
                    PhoneNumber = customerReg.PhoneNumber,
                    DateOfBirth = customerReg.DateOfBirth
                };

                return new ApiResponse<CustomerResponseDTO>(200, customerResponse);
            }
            catch(Exception ex) 
            {
                return new ApiResponse<CustomerResponseDTO>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");
            }
            
            

        }

        public async Task <ApiResponse<LoginResponseDTO>> LoginAsync(LoginDTO logDto)
        {
            try
            {
                var customer = await _context.Customers.AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Email == logDto.Email);

                if (customer == null)
                {
                    return new ApiResponse<LoginResponseDTO>(401, "Invalid email or password.");
                }
                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(logDto.Password, customer.Password);
                if (!isPasswordValid)
                {
                    return new ApiResponse<LoginResponseDTO>(401, "Invalid email or password.");
                }
                var loginResponse = new LoginResponseDTO
                {
                    Message = "Login successful.",
                    CustomerId = customer.Id,
                    CustomerName = $"{customer.FirstName} {customer.LastName}"
                };
                return new ApiResponse<LoginResponseDTO>(200, loginResponse);

            }
            catch(Exception ex)
            {
                return new ApiResponse<LoginResponseDTO>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");
            }
        }

        public async Task<ApiResponse<CustomerResponseDTO>> GetCustomerByIDAsync(int Id)
        {
            try
            {
                var customer = await _context.Customers.AsNoTracking().
                    FirstOrDefaultAsync(c => c.Id == Id);
                if (customer == null)
                {
                    return new ApiResponse<CustomerResponseDTO>(404, "Customer Not Found.");
                }
                var CustomerDto = new CustomerResponseDTO
                {
                    Id = customer.Id,
                    FirstName = customer.FirstName,
                    LastName = customer.LastName,
                    Email = customer.Email,
                    DateOfBirth = customer.DateOfBirth,
                    PhoneNumber = customer.PhoneNumber
                };
                return new ApiResponse<CustomerResponseDTO>(200, CustomerDto);
            }
            catch(Exception ex)
            {
                return new ApiResponse<CustomerResponseDTO>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");
            }
        }

        public async Task<ApiResponse<CustomerUpdateDTO>> UpdateCustomerAsync(CustomerUpdateDTO customerupdDTO)
        {
            try
            {
                var customer = await _context.Customers.AsNoTracking().
                    FirstAsync(c => c.Id == customerupdDTO.CustomerId);
                if (customer == null)
                {
                    return new ApiResponse<CustomerUpdateDTO>(404, "Customer Not Found.");
                }
                if (customer.Email != customerupdDTO.Email && await _context.Customers.AnyAsync(c => c.Email == customerupdDTO.Email))
                {
                    return new ApiResponse<CustomerUpdateDTO>(400, "Email is already in use.");
                }
                customer.FirstName = customerupdDTO.FirstName;
                customer.LastName = customerupdDTO.LastName;
                customer.Email = customerupdDTO.Email;  
                customer.PhoneNumber = customerupdDTO.PhoneNumber;
                customer.DateOfBirth = customerupdDTO.DateOfBirth;

                await _context.SaveChangesAsync();
                return new ApiResponse<CustomerUpdateDTO>(200, "Customer updated successfully");
            }
            catch(Exception ex)
            {
                return new ApiResponse<CustomerUpdateDTO>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");
            }

        }

        public async Task<ApiResponse<ConfimationDTO>> DeleteCustomerAsync(int Id)
        {
            try
            {
                var customer = _context.Customers.FirstOrDefault(c => c.Id == Id);
                if (customer == null)
                {
                    return new ApiResponse<ConfimationDTO>(404, "Customer Not Found.");
                }
                customer.IsActive = false;
                await _context.SaveChangesAsync();
                return new ApiResponse<ConfimationDTO>(200, "Customer Deleted Successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<ConfimationDTO>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");
            }
        }

        public async Task<ApiResponse<ConfimationDTO>> ChnagePasswordAsync (ChangePasswordDTO chngpass)
        {
            try
            {
                var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id ==chngpass.CustomerId);
                if  (customer == null || customer.IsActive) 
                {
                    return new ApiResponse<ConfimationDTO>(404, "Customer Not Found.");
                }
                bool isCurrentPasswordValid = BCrypt.Net.BCrypt.Verify(chngpass.CurrentPassword, customer.Password);
                if (!isCurrentPasswordValid)
                {
                    return new ApiResponse<ConfimationDTO>(401, "Current password is incorrect.");
                }
                
                customer.Password = BCrypt.Net.BCrypt.HashPassword(chngpass.NewPassword);
                await _context.SaveChangesAsync();

                return new ApiResponse<ConfimationDTO>(200,"password cjhanged successfully");
            }
            catch(Exception ex)
            {
                return new ApiResponse<ConfimationDTO>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");
            }
        }
    }

    
}
