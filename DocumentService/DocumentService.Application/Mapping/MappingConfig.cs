using AutoMapper;
using DocumentService.Application.DTO;
using DocumentService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentService.Application.Mapping
{
    public class MappingConfig : Profile
    {
        public MappingConfig()
        {
            CreateMap<Documents, DocumentsDTO>().ReverseMap();

            CreateMap<Documents, DocumentsDTO2>().ReverseMap();
        }
    }
}
