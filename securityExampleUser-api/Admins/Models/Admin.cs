using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace securityExampleStudent_api.Admins.Models
{
    [Table("admins")]
    public class Admin
    {
        [Key]
        [Column("id")]
        public string Id { get; set; }

        [Required]
        [Column("userName")]
        public string UserName { get; set; }

        [Required]
        [Column("role")]
        public string Role { get; set; }

        [Required]
        [Column("email")]
        public string Email { get; set; }

        [Required]
        [Column("passwordHash")]
        public string? PasswordHash { get; set; }

        [NotMapped]
        public string? Password {  get; set; }

        [Required]
        [Column("passwordSalt")]
        public string? PasswordSalt { get; set; }
    }
}
