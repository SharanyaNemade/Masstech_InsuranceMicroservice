using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditService.Application.DTO
{
    public class ErrorLogResponseDTO
    {
        public int ErrorId { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;

        public string? StackTrace { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
