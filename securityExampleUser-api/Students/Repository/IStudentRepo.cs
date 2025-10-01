using securityExampleStudent_api.Students.Dto;

namespace securityExampleStudent_api.Students.Repository
{
    public interface IStudentRepo
    {
        Task<GetAllStudentDto> GetAllAsync();
        Task<StudentResponse> CreateStudent(CreateRequestStudent studentReq);
        Task<StudentResponse> FindStudentByName(string name);
        Task<StudentResponse> DeleteStudent(string id);
        Task<StudentResponse> FindStudentById(string id);

    }
}
