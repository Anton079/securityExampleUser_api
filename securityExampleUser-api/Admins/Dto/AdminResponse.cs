namespace securityExampleStudent_api.Admins.Dto
{
    public class AdminResponse
    {
        public string UserName { get; set; }
        public string Role { get; set; }
        public string Email { get; set; }
        public string? PasswordHash { get; set; }
        public string? PasswordSalt { get; set; }
    }
}
