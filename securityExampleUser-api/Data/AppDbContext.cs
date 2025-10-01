using Microsoft.EntityFrameworkCore;
using securityExampleStudent_api.Admins.Models;
using securityExampleStudent_api.Books.Models;
using securityExampleStudent_api.Students.Models;

namespace securityExampleStudent_api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>();
            modelBuilder.Entity<Admin>();
            modelBuilder.Entity<Book>();
        }
    }
}
