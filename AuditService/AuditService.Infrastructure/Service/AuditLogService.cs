using AuditService.Application.DTO;
using AuditService.Application.Interface;
using AuditService.Domain.Models;
using AuditService.Infrastructure.Data;
using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditService.Infrastructure.Service
{
    public class AuditLogService : IAuditLogService
    {

        ApplicationDbContext db;
        IMapper mapper;
        IWebHostEnvironment env;
        //IFileService fileService;

        public AuditLogService(ApplicationDbContext db, IMapper mapper, IWebHostEnvironment env)
        {
            this.db = db;
            this.mapper = mapper;
            this.env = env;
            //this.fileService = fileService;
        }

        // Add
        public async Task AddAsync(CreateAuditLogDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var entity = new AuditLogs
            {
                ServiceName = dto.ServiceName,
                Action = dto.Action,
                UserId = dto.UserId,
                Details = dto.Details,

                // system fields
                Timestamp = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "System" // or from user context
            };

            await db.AuditLogs.AddAsync(entity);
            await db.SaveChangesAsync();
        }

        // Get all
        public async Task<IEnumerable<AuditLogResponseDTO>> GetAllAsync()
        {
            return await db.AuditLogs
                .Where(x => x.DeleteAt == null) // ignore deleted
                .OrderByDescending(x => x.Timestamp)
                .Select(x => new AuditLogResponseDTO
                {
                    LogId = x.LogId,
                    ServiceName = x.ServiceName,
                    Action = x.Action,
                    UserId = x.UserId,
                    Timestamp = x.Timestamp.ToLocalTime(),

                    Details = x.Details
                })
                .ToListAsync();
        }

        // Get by Id
        public async Task<AuditLogResponseDTO> GetByIdAsync(int id)
        {
            var log = await db.AuditLogs
                .Where(x => x.LogId == id && x.DeleteAt == null)
                .FirstOrDefaultAsync();

            if (log == null)
                throw new KeyNotFoundException("Audit log not found");

            return new AuditLogResponseDTO
            {
                LogId = log.LogId,
                ServiceName = log.ServiceName,
                Action = log.Action,
                UserId = log.UserId,
                Timestamp = log.Timestamp.ToLocalTime(),
                Details = log.Details
            };
        }

        public async Task UpdateAsync(int id, CreateAuditLogDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var existing = await db.AuditLogs.FindAsync(id);

            if (existing == null || existing.DeleteAt != null)
                throw new KeyNotFoundException("Audit log not found");

            existing.ServiceName = dto.ServiceName;
            existing.Action = dto.Action;
            existing.UserId = dto.UserId;
            existing.Details = dto.Details;

            // system fields
            existing.UpdatedAt = DateTime.UtcNow;
            existing.UpdatedBy = "System";

            await db.SaveChangesAsync();
        }

        // Delete (Soft Delete)
        public async Task DeleteAsync(int id)
        {
            var existing = await db.AuditLogs.FindAsync(id);

            if (existing == null || existing.DeleteAt != null)
                throw new KeyNotFoundException("Audit log not found");

            existing.DeleteAt = DateTime.UtcNow;
            existing.DeleteBy = "System";

            await db.SaveChangesAsync();
        }
    }
}
