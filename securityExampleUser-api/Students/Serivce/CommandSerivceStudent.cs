using AutoMapper;
using securityExampleStudent_api.Books.Dto;
using securityExampleStudent_api.Students.Dto;
using securityExampleStudent_api.Students.Exceptions;
using securityExampleStudent_api.Students.Repository;

namespace securityExampleStudent_api.Students.Serivce
{
    public class CommandSerivceStudent : ICommandServiceStudent
    {
        private readonly IStudentRepo _repo;
        private readonly IMapper _mapper;

        public CommandSerivceStudent(IStudentRepo repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<StudentResponse> CreateStudent(CreateRequestStudent request)
        {
            StudentResponse verfic = await _repo.FindStudentByName(request.UserName);

            if (verfic == null)
            {
                StudentResponse response = await _repo.CreateStudent(request);

                return response;
            }
            throw new StudentNotFoundException();
        }

        public async Task<StudentResponse> DeleteStudent(string id)
        {
            var existing = await _repo.FindStudentById(id);
            if (existing == null)
                throw new StudentNotFoundException();

            return await _repo.DeleteStudent(id);
        }
    }
}
