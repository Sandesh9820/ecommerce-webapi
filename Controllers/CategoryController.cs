using ECommerceWebApplication.Data;
using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.CategoryDTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;
using ECommerceWebApplication.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace ECommerceWebApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet("GetrCategoryById/{id}")]
        public async Task<ActionResult<ApiResponse<CategoryResponseDTO>>> GetCategoryByIdAsync([FromRoute] int id)
        {
            try
            {
                var response = await _categoryService.GetCategoryByIDAsync(id);
                if (response.StatusCode != 200)
                {
                    return StatusCode((int)response.StatusCode, response);

                }
                return Ok(response);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("CreateCategory")]
        public async Task<ActionResult<ApiResponse<CategoryResponseDTO>>> CreateCategoryAsync([FromBody] CategoryCreateDTO catdto)
        {
            try
            {
                var response = await _categoryService.CreateCategoryAsync(catdto);
                if (response.StatusCode != 200)
                {
                    return StatusCode((int)response.StatusCode, response);
                }
                return Ok(response);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("UpdateCustomer")]
        public async Task<ActionResult<ApiResponse<ConfimationDTO>>> UpdateCategoryAsync([FromBody] CategoryUpdateDTO categoryUpdateDTO)
        {
            try
            {
                var response = await _categoryService.CategoryUpdateAsync(categoryUpdateDTO);
                if (response.StatusCode != 200)
                {
                    return StatusCode((int)response.StatusCode, response);
                }
                return Ok(response);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("CategoryDelete/{id}")]
        public async Task<ActionResult<ApiResponse<ConfimationDTO>>> DeleteCategory([FromRoute] int id)
        {
            try
            {
                var response = await _categoryService.DeleteCategoryByIdAsync(id);
                if (response.StatusCode != 200)
                {
                    return StatusCode((int)response.StatusCode, response);
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetAllCategory")]
        public async Task<ActionResult<ApiResponse<IEnumerable<CategoryResponseDTO>>>> GetAllCategoryAsync()
        {
            try
            {
                var response = await _categoryService.GetAllCategory();
                if (response.StatusCode != 200)
                {
                    return StatusCode((int)response.StatusCode, response);
                }
                return Ok(response);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
