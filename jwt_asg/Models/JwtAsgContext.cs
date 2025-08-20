using Microsoft.EntityFrameworkCore;

namespace jwt_asg.Models
{
    public class JwtAsgContext(DbContextOptions<JwtAsgContext> options) : DbContext(options)
    {

        public DbSet<User> Users { get; set; }

        public DbSet<Employee> Employees { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasKey(u => u.uid);
            modelBuilder.Entity<Employee>().HasKey(e=>e.eid);

            modelBuilder.Entity<User>().HasData(
                new User { uid = 1, uname = "Admin", email = "admin@example.com", password = "admin123", role = "admin" },
                new User { uid = 2, uname = "John", email = "john@example.com", password = "john123", role = "user" },
                new User { uid = 3, uname = "Sara", email = "sara@example.com", password = "sara123", role = "user" }
            );

            modelBuilder.Entity<Employee>().HasData(
                new Employee { eid = 1, name = "Alex", sal = 50000 },
                new Employee { eid = 2, name = "Maria", sal = 60000 },
                new Employee { eid = 3, name = "David", sal = 55000 }
            );
        }
    }
}
