using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentService.Application.DTO
{
    public class DocumentsDTO
    {
        //public int document_id { get; set; }

        //public string? document_type { get; set; }

        //public string? document_name { get; set; }

        public int policy_id { get; set; }

        public IFormFile File { get; set; } = null!;

        //public string? CreatedAt { get; set; }

        //public DateTime CreatedBy { get; set; }

        //public string? UpdatedAt { get; set; }

        //public DateTime UpdatedBy { get; set; }

        //public string? DeleteAt { get; set; }

        //public DateTime DeleteBy { get; set; }
    }
}
