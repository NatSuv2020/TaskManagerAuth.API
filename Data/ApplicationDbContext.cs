using Microsoft.EntityFrameworkCore;
using TaskManagerAuth.API.Models;

namespace TaskManagerAuth.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
    }
}