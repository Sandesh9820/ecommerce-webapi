using ECommerceWebApplication.DTOs.CustomerDTOs;
using ECommerceWebApplication.DTOs.ProductDTOs;
using ECommerceWebApplication.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceWebApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }


        [HttpGet("GetProductByID/{id}")]
        public async Task<ActionResult<ProductResponseDTO>> GetProductByIdAsync([FromRoute] int id)
        {
            try
            {
                var response = await _productService.GetProductByIDAsync(id);
                if (response.StatusCode != 200)
                {
                    return StatusCode(Convert.ToInt16(response.StatusCode), response);
                }
                return Ok(response);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("CreateProduct")]
        public async Task<ActionResult<ProductResponseDTO>> CreateProductAsync([FromBody] ProductCreateDTO prddto)
        {
            try
            {
                var response = await _productService.CreateProductAsync(prddto);
                if (response.StatusCode != 200)
                {
                    return StatusCode(Convert.ToInt16(response.StatusCode), response);
                }
                return Ok(response);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("UpdateProduct")]
        public async Task<ActionResult<ProductUpdateDTO>> UpdateProductAsync([FromBody] ProductUpdateDTO prddto)
        {
            try
            {
                var response = await _productService.UpdateProductAsync(prddto);
                if (response.StatusCode != 200)
                {
                    return StatusCode(Convert.ToInt16(response.StatusCode), response);
                }
                return Ok(response);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("UpdateStatus")]
        public async Task<ActionResult<ConfimationDTO>> UpdateStatusAsync([FromBody] ProductStatusUpdateDTO productStatusUpdateDTO)
        {
            try
            {
                var response = await _productService.ChnageProductStatusAsync(productStatusUpdateDTO);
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

        [HttpDelete("DeleteProduct/{id}")]
        public async Task<ActionResult<ConfimationDTO>> DeleteProductAsync([FromRoute] int id)
        {
            try
            {
                var response = await _productService.DeleteProductAsync(id);
                if (response.StatusCode != 200)
                {
                    return StatusCode(Convert.ToInt16(response.StatusCode), response);
                }
                return Ok(response);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetAllProducts")]
        public async Task<ActionResult<IEnumerable<ProductResponseDTO>>> GetAllProductsAsync()
        {
            try
            {
                var response = await _productService.GetAllProductsAsync();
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

        [HttpGet("GetProductsByCategory/{CategoryId}")]
        public async Task<ActionResult<IEnumerable<ProductResponseDTO>>> GetProductByCategoryAsync([FromRoute] int CategoryId)
        {
            try
            {
                var response = await _productService.GetProductsByCategoryAsync(CategoryId);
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
