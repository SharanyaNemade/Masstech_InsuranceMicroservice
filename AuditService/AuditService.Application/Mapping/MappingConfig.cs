using AuditService.Application.DTO;
using AuditService.Domain.Models;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditService.Application.Mapping
{
    public class MappingConfig : Profile
    {
        public MappingConfig()
        {
            CreateMap<AuditLogs, AuditLogResponseDTO>().ReverseMap();
            CreateMap<AuditLogs, CreateAuditLogDTO>().ReverseMap();
            CreateMap<ErrorLogs, ErrorLogResponseDTO>().ReverseMap();
            CreateMap<ErrorLogs, CreateErrorLogDTO>().ReverseMap();
        }
    }
}
