
using AutoMapper;
using Microsoft.VisualBasic;
using securityExampleStudent_api.Admins.Models;
using securityExampleStudent_api.Admins.Repository;
using securityExampleStudent_api.Auth.Service;
using securityExampleStudent_api.Students.Repository;
using securityExampleUser_api.Admins.Exceptions;
using securityExampleUser_api.Auth.Models;
using securityExampleUser_api.System.Id;

namespace securityExampleStudent_api.Admins.Service
{
    public class CommandServiceAdmin : ICommandServiceAdmin
    {
        private readonly IAdminRepo _repo;
        private readonly IMapper _mapper;

        public CommandServiceAdmin(IAdminRepo repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<Admin> CreateAdmin(Admin admin)
        {
            if (string.IsNullOrWhiteSpace(admin.UserName))
                throw new InvalidName();
            if (string.IsNullOrWhiteSpace(admin.Email))
                throw new InvalidName();

            admin.Id = IdGenerator.New("admin");
            admin.Role = string.IsNullOrWhiteSpace(admin.Role) ? SystemRoles.Admin : SystemRoles.Normalize(admin.Role);

            if (!string.IsNullOrWhiteSpace(admin.Password))
            { 
                var hp = PasswordHasher.HashPaswword(admin.Password);
                admin.PasswordHash = hp.Hash;
                admin.PasswordSalt = hp.Salt;
                admin.Password = null;
            }

            return await _repo.CreateAdmin(admin);
        }
    }
}
