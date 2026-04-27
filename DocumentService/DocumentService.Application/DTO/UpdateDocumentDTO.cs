using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentService.Application.DTO
{
    public class UpdateDocumentDTO
    {

        public int policy_id { get; set; }

        public IFormFile? File { get; set; } 
    }
}
