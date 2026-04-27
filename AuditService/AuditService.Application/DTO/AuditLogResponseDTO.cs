using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditService.Application.DTO
{
    public class AuditLogResponseDTO
    {
        public int LogId { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public string Action { get; set; } = string.Empty;

        public string? UserId { get; set; }

        public DateTime Timestamp { get; set; }

        public string? Details { get; set; }
    }
}
