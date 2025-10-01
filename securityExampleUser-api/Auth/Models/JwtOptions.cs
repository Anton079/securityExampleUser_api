using System.ComponentModel.DataAnnotations;

namespace securityExampleUser_api.Auth.Models
{
    public class JwtOptions
    {
        private const int DefaultLifeTimeMinutes = 60;

        [Required]
        public string Issuer { get; set; } = string.Empty;

        [Required]
        public string Audience { get; set; } = string.Empty;

        [Required]
        public string Key { get; set; } = string.Empty;

        public int AccessTokenLifetimeMinutes { get; set; } = DefaultLifeTimeMinutes;

        public int GetValidatedLifetime()
        {
            return AccessTokenLifetimeMinutes > 0 ? AccessTokenLifetimeMinutes : DefaultLifeTimeMinutes;
        }
    }
}
