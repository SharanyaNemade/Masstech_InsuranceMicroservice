using AuditService.Application.DTO;
using AuditService.Application.Interface;
using AuditService.Domain.Models;
using AuditService.Infrastructure.Data;
using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditService.Infrastructure.Service
{
    public class ErrorLogService : IErrorLogService
    {

        ApplicationDbContext db;
        IMapper mapper;
        IWebHostEnvironment env;

        public ErrorLogService(ApplicationDbContext db, IMapper mapper, IWebHostEnvironment env)
        {
            this.db = db;
            this.mapper = mapper;
            this.env = env;
        }


        // Add
            public async Task AddAsync(CreateErrorLogDTO dto)
            {
                if (dto == null)
                    throw new ArgumentNullException(nameof(dto));

                var entity = new ErrorLogs
                {
                    ServiceName = dto.ServiceName,
                    ErrorMessage = dto.ErrorMessage,
                    StackTrace = dto.StackTrace,

                    // System-controlled
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "System"
                };

                await db.ErrorLogs.AddAsync(entity);
                await db.SaveChangesAsync();
            }

            // Get all
            public async Task<IEnumerable<ErrorLogResponseDTO>> GetAllAsync()
            {
                return await db.ErrorLogs
                    .OrderByDescending(x => x.CreatedAt)
                    .Select(x => new ErrorLogResponseDTO
                    {
                        ErrorId = x.ErrorId,
                        ServiceName = x.ServiceName,
                        ErrorMessage = x.ErrorMessage,
                        StackTrace = x.StackTrace,
                        CreatedAt = x.CreatedAt.ToLocalTime()
                    })
                    .ToListAsync();
            }

            // Get by Id
            public async Task<ErrorLogResponseDTO> GetByIdAsync(int id)
            {
                var error = await db.ErrorLogs.FindAsync(id);

                if (error == null)
                    throw new KeyNotFoundException($"ErrorLog with ID {id} not found");

                return new ErrorLogResponseDTO
                {
                    ErrorId = error.ErrorId,
                    ServiceName = error.ServiceName,
                    ErrorMessage = error.ErrorMessage,
                    StackTrace = error.StackTrace,
                    CreatedAt = error.CreatedAt.ToLocalTime()
                };
            }

            //  Update
            public async Task UpdateAsync(int id, CreateErrorLogDTO dto)
            {
                if (dto == null)
                    throw new ArgumentNullException(nameof(dto));

                var existing = await db.ErrorLogs.FindAsync(id);

                if (existing == null)
                    throw new KeyNotFoundException($"ErrorLog with ID {id} not found");

                existing.ServiceName = dto.ServiceName;
                existing.ErrorMessage = dto.ErrorMessage;
                existing.StackTrace = dto.StackTrace;
                existing.UpdatedBy = "System";

                existing.UpdatedAt = DateTime.UtcNow;

                await db.SaveChangesAsync();
            }

        // Delete
        public async Task DeleteAsync(int id)
        {
            var error = await db.ErrorLogs.FindAsync(id);

            if (error == null)
                throw new KeyNotFoundException($"ErrorLog with ID {id} not found");

            // Here soft delete is used instead of hard delete
            error.DeleteAt = DateTime.UtcNow;
            error.DeleteBy = "System"; 

            await db.SaveChangesAsync();
        }
    }
}
