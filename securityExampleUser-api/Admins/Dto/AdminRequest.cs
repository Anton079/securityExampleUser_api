using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace securityExampleStudent_api.Admins.Dto
{
    public class AdminRequest
    {
        public string Id { get; set; }
        public string UserName { get; set; }

        public string Role { get; set; }


        public string Email { get; set; }

  
        public string? PasswordHash { get; set; }

        public string? PasswordSalt { get; set; }
    }
}
