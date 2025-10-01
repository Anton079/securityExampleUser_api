using securityExampleStudent_api.Students.Dto;

namespace securityExampleStudent_api.Students.Serivce
{
    public interface IQueryServiceStudent
    {
        Task<GetAllStudentDto> GetAllAsync();
    }
}
