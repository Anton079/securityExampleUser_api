using securityExampleUser_api.Auth.Models;
using System.Security.Claims;

namespace securityExampleUser_api.Auth.Service
{
    public interface IJwtTokenGenerator
    {
        GeneratedJwt GenerateToken(AuthentificatedUser user, IEnumerable<Claim>? customClaims = null);
    }
}
