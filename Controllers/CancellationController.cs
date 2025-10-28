using ECommerceWebApplication.DTOs.CancellationDTOs;
using ECommerceWebApplication.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceWebApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CancellationController:ControllerBase
    {
        private readonly ICancellationService _cancellationService;
        public CancellationController(ICancellationService cancellationService)
        {
            _cancellationService = cancellationService;
        }

        [HttpPost("CreateCancellation")]
        public async Task<ActionResult<CancellationResponseDTO>> RequestCancellationAsync([FromBody] CancellationRequestDTO cancellationRequestDTO)
        {
            try
            {
                var response = await _cancellationService.RequestCancellationAsync(cancellationRequestDTO);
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

        [HttpGet("GetCancellationById/{id}")]
        public async Task<ActionResult<CancellationResponseDTO>> GetCancellationByID([FromRoute] int id)
        {
            try
            {
                var response = await _cancellationService.GetCancellationByID(id);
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
        [HttpGet("GetAllCancellations")]
        public async Task<ActionResult<CancellationResponseDTO>> GetAllCancellations()
        {
            try
            {
                var response = await _cancellationService.GetAllCancellations();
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

        [HttpPut("UpdateCancellationStatus")]
        public async Task<ActionResult<CancellationResponseDTO>> UpdateCancellationStatusAsync([FromBody] CancellationUpdateStatusDTO cancellationupddto)
        {
            try
            {
                var response = await _cancellationService.UpdateCancellationStatusAsync(cancellationupddto);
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
