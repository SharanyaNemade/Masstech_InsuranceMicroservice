using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditService.Application.DTO
{
    public class CreateAuditLogDTO
    {
        public string ServiceName { get; set; } = string.Empty;

        public string Action { get; set; } = string.Empty;

        public string? UserId { get; set; }

        public string? Details { get; set; }
    }
}
