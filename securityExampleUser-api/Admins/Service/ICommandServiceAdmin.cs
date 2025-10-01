using securityExampleStudent_api.Admins.Models;

namespace securityExampleStudent_api.Admins.Service
{
    public interface ICommandServiceAdmin
    {
        Task<Admin> CreateAdmin(Admin admin);
    }
}
