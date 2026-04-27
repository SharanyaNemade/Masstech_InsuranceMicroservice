using AuditService.Application.DTO;
using AuditService.Application.Interface;
using AuditService.Domain.Models;
using AuditService.Infrastructure.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditService.Controllers
{
    [Route("audit")]
    [ApiController]
    public class AuditController : ControllerBase
    {
        IAuditLogService service;

        public AuditController(IAuditLogService service)
        {
            this.service = service;
        }


        // Get all
        [HttpGet]
        [Route("getall")]
        public async Task<ActionResult<List<AuditLogResponseDTO>>> GetAllAuditLogs()
        {
            var logs = await service.GetAllAsync();
            return Ok(ApiResponse<List<AuditLogResponseDTO>>
                .SuccessResponse(logs.ToList(), "Audit logs fetched successfully"));
        }

        // Get by Id
        [HttpGet]
        [Route("getByid/{id}")]
        public async Task<ActionResult<ApiResponse<AuditLogResponseDTO>>> GetAuditLogById(int id)
        {
            var log = await service.GetByIdAsync(id);

            if (log == null)
                return NotFound(ApiResponse<string>.ErrorResponse("Audit log not found"));

            return Ok(ApiResponse<AuditLogResponseDTO>
                .SuccessResponse(log, "Audit log fetched successfully"));
        }

        // Post
        [HttpPost]
        [Route("addAuditLog")]
        public async Task<IActionResult> AddAuditLog([FromBody] CreateAuditLogDTO dto)
        {
            await service.AddAsync(dto);

            return Ok(ApiResponse<CreateAuditLogDTO>
                .SuccessResponse(dto, "Audit log created successfully"));
        }

        // Put
        [HttpPut]
        [Route("updateAuditLog/{id}")]
        public async Task<IActionResult> UpdateAuditLog(int id, [FromBody] CreateAuditLogDTO dto)
        {
            await service.UpdateAsync(id, dto);

            return Ok(ApiResponse<int>
                .SuccessResponse(id, "Audit log updated successfully"));
        }



        // Delete
        [HttpDelete]
        [Route("deleteAuditLog/{id}")]
        public async Task<IActionResult> DeleteAuditLog(int id)
        {
            await service.DeleteAsync(id);

            return Ok(ApiResponse<int>
                .SuccessResponse(id, "Audit log deleted successfully"));
        }
    }
}




        // POST: Add Audit Log
        //[HttpPost]
        //public async Task<IActionResult> AddAuditLog([FromBody] CreateAuditLogDTO dto)
        //{
        //    if (dto == null)
        //        return BadRequest("Invalid data");

        //    await service.AddAsync(dto);

        //    return Ok(new
        //    {
        //        success = true,
        //        message = "Audit log created successfully"
        //    });
        //}

        //// GET: Get All Logs
        //[HttpGet]
        //public async Task<IActionResult> GetAllLogs()
        //{
        //    var logs = await service.GetAllAsync();

        //    return Ok(new
        //    {
        //        success = true,
        //        data = logs
        //    });
        //}

        //// GET: Get By Id
        //[HttpGet("{id}")]
        //public async Task<IActionResult> GetById(int id)
        //{
        //    try
        //    {
        //        var log = await service.GetByIdAsync(id);

        //        return Ok(new
        //        {
        //            success = true,
        //            data = log
        //        });
        //    }
        //    catch (KeyNotFoundException ex)
        //    {
        //        return NotFound(new
        //        {
        //            success = false,
        //            message = ex.Message
        //        });
        //    }
        //}

        //// PUT: Update
        //[HttpPut("{id}")]
        //public async Task<IActionResult> UpdateAuditLog(int id, [FromBody] CreateAuditLogDTO dto)
        //{
        //    if (dto == null)
        //        return BadRequest("Invalid data");

        //    try
        //    {
        //        await service.UpdateAsync(id, dto);

        //        return Ok(new
        //        {
        //            success = true,
        //            message = "Audit log updated successfully"
        //        });
        //    }
        //    catch (KeyNotFoundException ex)
        //    {
        //        return NotFound(new
        //        {
        //            success = false,
        //            message = ex.Message
        //        });
        //    }
        //}

        //// DELETE: Delete
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteAuditLog(int id)
        //{
        //    try
        //    {
        //        await service.DeleteAsync(id);

        //        return Ok(new
        //        {
        //            success = true,
        //            message = "Audit log deleted successfully"
        //        });
        //    }
        //    catch (KeyNotFoundException ex)
        //    {
        //        return NotFound(new
        //        {
        //            success = false,
        //            message = ex.Message
        //        });
        //    }
        //}