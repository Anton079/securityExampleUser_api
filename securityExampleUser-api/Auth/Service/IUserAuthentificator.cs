using securityExampleUser_api.Auth.Models;

namespace securityExampleUser_api.Auth.Service
{
    public interface IUserAuthentificator
    {
        Task<AuthentificatedUser?> AuthenticateAsync(string username, string password, CancellationToken cancellationToken = default);
    }
}
