using AuditService.Application.DTO;
using AuditService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditService.Application.Interface
{
    public interface IAuditLogService
    {
        //Task<IEnumerable<AuditLogs>> GetAllAsync();

        //Task<AuditLogs?> GetByIdAsync(int id);

        Task<IEnumerable<AuditLogResponseDTO>> GetAllAsync();
        Task<AuditLogResponseDTO> GetByIdAsync(int id);

        Task AddAsync(CreateAuditLogDTO dto);

        Task UpdateAsync(int id, CreateAuditLogDTO dto);

        Task DeleteAsync(int id);
    }
}
