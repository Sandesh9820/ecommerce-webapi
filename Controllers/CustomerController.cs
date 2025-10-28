using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;
using ECommerceWebApplication.Services;
using ECommerceWebApplication.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceWebApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerservice;

        public CustomerController(ICustomerService customerService)
        {
            _customerservice = customerService;
        }

        [HttpPost("customerRegistration")]
        public async Task<ActionResult<ApiResponse<CustomerResponseDTO>>> CustomerRegisAsync([FromBody] CustomerRegistrationDTO customerDto)
        {
            var response = await _customerservice.RegisterCustomerAsync(customerDto);

            if (response.StatusCode != 200)
            {
                return StatusCode(Convert.ToInt16(response.StatusCode), response);
            }
            return Ok(response);
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<LoginResponseDTO>>> LoginAsync([FromBody] LoginDTO LogDto)
        {
            var response = await _customerservice.LoginAsync(LogDto);
            if (response.StatusCode != 200)
            {
                return StatusCode((int)response.StatusCode, response);
            }
            return Ok(response);

        }

        [HttpGet("GetCustomerByID/{Id}")]
        public async Task<ActionResult<ApiResponse<CustomerResponseDTO>>> GetCustomerByID([FromRoute] int Id)
        {
            var response = await _customerservice.GetCustomerByIDAsync(Id);
            if (response.StatusCode != 200)
            {
                return StatusCode((int)response.StatusCode, response);
            }
            return Ok(response);
        }

        [HttpPut("UpdateCustomer")]
        public async Task<ActionResult<ApiResponse<CustomerUpdateDTO>>> UpdateCustomerAsync (CustomerUpdateDTO customerUpdateDTO)
        {
            var response = await _customerservice.UpdateCustomerAsync(customerUpdateDTO);
            if (response.StatusCode != 200)
            {
                return StatusCode((int)response.StatusCode, response);
            }
            return Ok(response);
        }

        [HttpDelete("DeleteCustomer/{id}")]
        public async Task<ActionResult<ApiResponse<ConfimationDTO>>> DeleteCustomerAsync([FromRoute] int id)
        {
            var response  = await _customerservice.DeleteCustomerAsync(id);
            if (response.StatusCode != 200)
            {
                return StatusCode((int)response.StatusCode, response);
            }
            return Ok(response);
        }

        [HttpPost("ChangePassword")]
        public async Task<ActionResult<ApiResponse<ConfimationDTO>>> ChangePasswordAsync([FromBody] ChangePasswordDTO ChngDto)
        {
            var response = await _customerservice.ChnagePasswordAsync(ChngDto);
            if (response.StatusCode != 200)
            {
                return StatusCode((int)response.StatusCode, response);
            }
            return Ok(response);
        }
    }
}
