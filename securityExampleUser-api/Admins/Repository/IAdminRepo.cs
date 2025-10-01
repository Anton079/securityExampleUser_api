using Microsoft.AspNetCore.Mvc;
using securityExampleStudent_api.Admins.Dto;
using securityExampleStudent_api.Admins.Models;

namespace securityExampleStudent_api.Admins.Repository
{
    public interface IAdminRepo
    {
        Task<Admin> CreateAdmin(Admin admin);
    }
}
