using ECommerceWebApplication.DTOs.CustomerDTOs;
using ECommerceWebApplication.DTOs.OrderDTO;
using ECommerceWebApplication.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace ECommerceWebApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost("CreateOrder")]
        public async Task<ActionResult<OrderResponseDTO>> CreateOrderAsync([FromBody] OrderCreateDTOs ordCreateDto)
        {
            try
            {
                var response = await _orderService.CreateOrderAsync(ordCreateDto);
                if (response.StatusCode != 200)
                {
                    return StatusCode(Convert.ToInt16(response.StatusCode), response);
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetOrderById/{Id}")]
        public async Task<ActionResult<OrderResponseDTO>> GetOrderByIDAsync([FromRoute] int Id)
        {
            try
            {
                var response = await _orderService.GetOrderByIDAsync(Id);
                if (response.StatusCode != 200)
                {
                    return StatusCode(Convert.ToInt16(response.StatusCode), response);
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("UpdateOrderStatus")]
        public async Task<ActionResult<ConfimationDTO>> UpdateOrderAsync([FromBody] OrderStatusDTO orderStatus)
        {
            try
            {
                var response = await _orderService.UpdateOrderAsync(orderStatus);
                if (response.StatusCode != 200)
                {
                    return StatusCode(Convert.ToInt16(response.StatusCode), response);
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetOrders")]
        public async Task<ActionResult<OrderResponseDTO>> GetAllOrdersAsync()
        {
            try
            {
                var response = await _orderService.GetAllOrderAsync();
                if (response.StatusCode != 200)
                {
                    return StatusCode(Convert.ToInt16(response.StatusCode), response);
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetOrdersByCustomer/{CustomerId}")]
        public async Task<ActionResult<OrderResponseDTO>> GetAllOrdersAsync([FromRoute] int CustomerId)
        {
            try
            {
                var response = await _orderService.GetOrderByCustomerIdAsync(CustomerId);
                if (response.StatusCode != 200)
                {
                    return StatusCode(Convert.ToInt16(response.StatusCode), response);
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
