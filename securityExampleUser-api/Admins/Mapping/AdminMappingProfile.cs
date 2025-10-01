using AutoMapper;
using securityExampleStudent_api.Admins.Dto;
using securityExampleStudent_api.Students.Dto;
using securityExampleStudent_api.Students.Models;

namespace securityExampleStudent_api.Admins.Mapping
{
    public class AdminMappingProfile : Profile
    {
        public AdminMappingProfile()
        {
            CreateMap<AdminRequest, Student>();
            CreateMap<Student, AdminResponse>();
        }
    }
}
