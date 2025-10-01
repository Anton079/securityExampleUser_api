using securityExampleStudent_api.Students.Dto;

namespace securityExampleStudent_api.Students.Serivce
{
    public interface ICommandServiceStudent
    {
        Task<StudentResponse> CreateStudent(CreateRequestStudent request);
        Task<StudentResponse> DeleteStudent(string id);
    }
}
