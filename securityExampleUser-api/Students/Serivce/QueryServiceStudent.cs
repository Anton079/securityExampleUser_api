using AutoMapper;
using securityExampleStudent_api.Students.Dto;
using securityExampleStudent_api.Students.Exceptions;
using securityExampleStudent_api.Students.Repository;

namespace securityExampleStudent_api.Students.Serivce
{
    public class QueryServiceStudent:IQueryServiceStudent
    {
        private readonly IStudentRepo _repo;
        private readonly IMapper _mapper;

        public QueryServiceStudent(IStudentRepo repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<GetAllStudentDto> GetAllAsync()
        {
            GetAllStudentDto result = await _repo.GetAllAsync();

            if(result !=  null)
            {
                return result;
            }

            throw new StudentNotFoundException();
        }
    }
}
