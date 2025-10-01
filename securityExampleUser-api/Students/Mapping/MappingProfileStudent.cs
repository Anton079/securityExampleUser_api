using AutoMapper;
using securityExampleStudent_api.Students.Dto;
using securityExampleStudent_api.Students.Models;

namespace securityExampleStudent_api.Students.Mapping
{
    public class MappingProfileStudent:Profile
    {
        public MappingProfileStudent()
        {
            CreateMap<CreateRequestStudent, Student>();
            CreateMap<Student, StudentResponse>();
        }
    }
}
