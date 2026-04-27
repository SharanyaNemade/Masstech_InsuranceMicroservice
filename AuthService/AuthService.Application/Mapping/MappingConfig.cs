using AuthService.Application.DTO;
using AuthService.Domain.Models;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.Mapping
{
    public class MappingConfig : Profile
    {

        public MappingConfig()
        {

            CreateMap<User, UserDTO>();
            CreateMap<User, RegisterUserDTO>().ReverseMap();

        }
    }
}
