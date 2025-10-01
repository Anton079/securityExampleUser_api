using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using securityExampleStudent_api.Auth.Service;
using securityExampleStudent_api.Data;
using securityExampleUser_api.Auth.Models;
using System.Linq;

namespace securityExampleUser_api.Auth.Service
{
    public class UserAuthentificator: IUserAuthentificator
    {
        private readonly AppDbContext _db;
        private readonly IReadOnlyDictionary<string, DefaultUser> _default;
        private readonly ILogger<UserAuthentificator> _logger;

        public UserAuthentificator(AppDbContext? db, IOptions<AuthDefaults> defaults, ILogger<UserAuthentificator> logger)
        {
            _db = db;
            _logger = logger;
            _default = BuildDefault(defaults?.Value);
        }
        //student
        public async Task<AuthentificatedUser?> AuthenticateAsync(string  username, string password, CancellationToken cancellationToken = default)
        {
            if(string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            var normalizedUsername = username.Trim();

            if(_db != null)
            {
                var user = await TryAuthentificareUser(normalizedUsername, password, cancellationToken);
                if (user != null)
                {
                    return user;
                }

                var admin = await TryAuthentificateAdmin(normalizedUsername, password, cancellationToken);
                if (admin != null)
                {
                    return admin;
                }
            }

            if(_default.TryGetValue(normalizedUsername, out var fallback) && string.Equals(fallback.Password, password, StringComparison.Ordinal))
            {
                var displayName = string.IsNullOrWhiteSpace(fallback.DisplayName) ? fallback.Username :fallback.DisplayName;
                var Role = string.IsNullOrWhiteSpace(fallback.Role) ? SystemRoles.User : SystemRoles.Normalize(fallback.Role);
                return new AuthentificatedUser(fallback.Username, displayName, Role);
            }

            return null;
        }

        public async Task<AuthentificatedUser?> TryAuthentificareUser(string username, string password, CancellationToken cancellationToken)
        {
            if(_db == null)
            {
                return null;
            }

            var user = await _db.Students.AsNoTracking()
                .Where(s => s.Email == username)
                .Select(s => new
                {
                    s.Email,
                    s.UserName,
                    s.Role,
                    s.PasswordHash,
                    s.PasswordSalt
                })
                .FirstOrDefaultAsync(cancellationToken);

            if(user != null && !string.IsNullOrEmpty(user.PasswordHash) && !string.IsNullOrEmpty(user.PasswordSalt))
            {
                if(PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt))
                {
                    var role = string.IsNullOrEmpty(user.Role) ? SystemRoles.User : SystemRoles.Normalize(user.Role);
                }

                _logger.LogInformation("Failed password verification for student {Username}", username);
            }
            return null;
        }

        private async Task<AuthentificatedUser?> TryAuthentificateAdmin(string username, string password, CancellationToken cancellationToken)
        {
            if(_db == null)
            {
                return null;
            }

            var admin = await _db.Admins.AsNoTracking()
                .Where(a => a.Email == username)
                .Select(a => new
                {
                    a.Email,
                    a.UserName,
                    a.Role,
                    a.PasswordHash,
                    a.PasswordSalt
                })
                .FirstOrDefaultAsync(cancellationToken);

            if(admin != null && !string.IsNullOrEmpty(admin.PasswordHash)&& !string.IsNullOrEmpty(admin.PasswordSalt))
            {
                if(PasswordHasher.Verify(password, admin.PasswordHash, admin.PasswordSalt))
                {
                    var role = string.IsNullOrWhiteSpace(admin.Role) ? SystemRoles.Admin : SystemRoles.Normalize(admin.Role);
                    return new AuthentificatedUser(admin.Email!, admin.UserName!, role);
                }

                _logger.LogInformation("Failder password verification for student {Username}", username);
            }

            return null;
        }

        private static IReadOnlyDictionary<string, DefaultUser> BuildDefault(AuthDefaults defaults)
        {
            if (defaults?.Users != null && defaults.Users.Count > 0)
            {
                return defaults.Users
                    .Where(u => !string.IsNullOrWhiteSpace(u.Username) && !string.IsNullOrWhiteSpace(u.Password))
                    .ToDictionary(u => u.Username, u => u, StringComparer.OrdinalIgnoreCase);
            }

            return new Dictionary<string, DefaultUser>(StringComparer.OrdinalIgnoreCase)
            {
                ["admin"] = new DefaultUser { Username = "admin", Password = "admin", Role = SystemRoles.Admin },
                ["user"] = new DefaultUser { Username = "user", Password = "user", Role = SystemRoles.Admin },
            };
        }

    }
}
