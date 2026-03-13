using Microsoft.EntityFrameworkCore;
using MVVMApi.Models;

namespace MVVMApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<LoginUser> LoginUsers { get; set; }
        public DbSet<Employee> Employees { get; set; }
    }
}