using Microsoft.EntityFrameworkCore;

namespace LoggingPostgres.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
       : base(options)
        { }

        public DbSet<User> UserData { get; set; }
    }

    public class User
    {
        public int Id { get; set; }
        public string name { get; set; }

    }
}
