namespace securityExampleUser_api.Admins.Dto
{
    public class AdminCreateRequest
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string? Password { get; set; }
    }
}
