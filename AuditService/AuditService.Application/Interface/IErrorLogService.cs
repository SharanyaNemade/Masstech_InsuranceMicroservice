using AuditService.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditService.Application.Interface
{
        public interface IErrorLogService
        {
            Task AddAsync(CreateErrorLogDTO dto);

            Task<IEnumerable<ErrorLogResponseDTO>> GetAllAsync();

            Task<ErrorLogResponseDTO> GetByIdAsync(int id);

            Task UpdateAsync(int id, CreateErrorLogDTO dto);

            Task DeleteAsync(int id);
        }
}
