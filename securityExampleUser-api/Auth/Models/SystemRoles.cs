namespace securityExampleUser_api.Auth.Models
{
    public class SystemRoles
    {
        public const string Admin = "Admin";
        public const string User = "Student";

        public static string Normalize(string? role)
        {
            if (string.IsNullOrWhiteSpace(role))
            {
                return string.Empty;
            }

            var trimed = role.Trim();
            if (string.Equals(trimed, Admin, StringComparison.OrdinalIgnoreCase))
            {
                return Admin;
            }

            if (string.Equals(trimed, User, StringComparison.OrdinalIgnoreCase))
            {
                return User;
            }

            return trimed;
        }
    }
}
