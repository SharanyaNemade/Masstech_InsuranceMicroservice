using AuditService.Application.DTO;
using AuditService.Application.Interface;
using AuditService.Infrastructure.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditService.Controllers
{
    [Route("error")]
    [ApiController]
    public class ErrorController : ControllerBase
    {
        IErrorLogService service;

        public ErrorController(IErrorLogService service)
        {
            this.service = service;
        }


        // Get all
        [HttpGet]
        [Route("getall")]
        public async Task<ActionResult<List<ErrorLogResponseDTO>>> GetAllErrors()
        {
            var errors = await service.GetAllAsync();

            return Ok(ApiResponse<List<ErrorLogResponseDTO>>
                .SuccessResponse(errors.ToList(), "Error logs fetched successfully"));
        }

        // Get by Id
        [HttpGet]
        [Route("getByid/{id}")]
        public async Task<ActionResult<ApiResponse<ErrorLogResponseDTO>>> GetErrorById(int id)
        {
            var error = await service.GetByIdAsync(id);

            if (error == null)
                return NotFound(ApiResponse<string>.ErrorResponse("Error log not found"));

            return Ok(ApiResponse<ErrorLogResponseDTO>
                .SuccessResponse(error, "Error log fetched successfully"));
        }

        // Post
        [HttpPost]
        [Route("addErrorLog")]
        public async Task<IActionResult> AddErrorLog([FromBody] CreateErrorLogDTO dto)
        {
            await service.AddAsync(dto);

            return Ok(ApiResponse<CreateErrorLogDTO>
                .SuccessResponse(dto, "Error log created successfully"));
        }

        // Put
        [HttpPut]
        [Route("updateErrorLog/{id}")]
        public async Task<IActionResult> UpdateErrorLog(int id, [FromBody] CreateErrorLogDTO dto)
        {
            await service.UpdateAsync(id, dto);

            return Ok(ApiResponse<int>
                .SuccessResponse(id, "Error log updated successfully"));
        }

        // Delete
        [HttpDelete]
        [Route("deleteErrorLog/{id}")]
        public async Task<IActionResult> DeleteErrorLog(int id)
        {
            await service.DeleteAsync(id);

            return Ok(ApiResponse<int>
                .SuccessResponse(id, "Error log deleted successfully"));
        }

    }
}
