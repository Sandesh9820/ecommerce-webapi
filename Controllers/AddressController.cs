using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.AddressDTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;
using ECommerceWebApplication.Services;
using ECommerceWebApplication.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceWebApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _addressService;
        public AddressController(IAddressService service)
        {
            _addressService = service;
        }

        [HttpPost("CreateAddress")]
        public async Task<ActionResult<ApiResponse<AddressResponseDTO>>> CreateAddressAsync([FromBody] AddressCreateDTO adddto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var response = await _addressService.AddressCreateAsync(adddto);

            if(response.StatusCode != 200)
            {
                return StatusCode((int)response.StatusCode, response);
            }
            return Ok(response);
        }

        [HttpGet("GetAddressById/{id}")]
        public async Task<ActionResult<AddressResponseDTO>> GetAddressByID([FromRoute] int id)
        {
            try
            {
                var response = await _addressService.GetAddressbyId(id);
                if (response.StatusCode != 200)
                {
                    return StatusCode((int)response.StatusCode, response);
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPut("UpdateAddress")]
        public async Task<ActionResult<AddressResponseDTO>> UpdateCustomerAsync([FromBody] AddressUpdateDTO addudto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                var response = await _addressService.UpdateAddress(addudto);
                if (response.StatusCode != 200)
                {
                    return StatusCode((int)response.StatusCode, response);
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("DeleteAddress/{id}")]
        public async Task<ActionResult<ConfimationDTO>> DeletCustomerAsync([FromRoute] int id)
        {
            try
            {
                var response = await _addressService.DeleteAddress(id);
                if (response.StatusCode != 200)
                {
                    return StatusCode((int)response.StatusCode, response);
                }
                return Ok(response);
            }
            catch(Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("GetCustomerAddresses/{CustomerId}")]
        public async Task<ActionResult<IEnumerable<AddressResponseDTO>>> GetAddressByCustomerAsync ([FromRoute] int CustomerId)
        {
            try
            {
                var response = await _addressService.GetAddressByCustomer(CustomerId);
                if (response.StatusCode != 200)
                {
                    return StatusCode((int)response.StatusCode, response);
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
