using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using securityExampleStudent_api.Books.Models;

namespace securityExampleStudent_api.Students.Models
{
    [Table("students")]
    public class Student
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

        [Required]
        [Column("passwordSalt")]
        public string? PasswordSalt { get; set; }

        public List<Book> Books { get; set; } = new();
    }
}
