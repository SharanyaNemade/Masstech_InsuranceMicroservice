using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentService.Domain.Models
{
    public class Documents
    {
        [Key]
        public int document_id { get; set; }

        public string? document_type { get; set; }

        public string? document_name { get; set; }

        public string? document_path { get; set; }

        public int policy_id { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }

        public DateTime? DeleteAt { get; set; }

        public string? DeleteBy { get; set; }
    }
}
