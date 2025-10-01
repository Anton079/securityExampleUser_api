using AutoMapper;
using securityExampleStudent_api.Admins.Repository;
using System.Runtime.CompilerServices;

namespace securityExampleStudent_api.Admins.Service
{
    public class QueryServiceAdmin : IQueryServiceAdmin
    {
        private readonly IAdminRepo _repo;
        private readonly IMapper _mapper;

        public QueryServiceAdmin(IAdminRepo repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
    }
}
