using authentication_api.Models;
using Microsoft.EntityFrameworkCore;

namespace authentication_api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<User> Users => Set<User>();
    }

}
