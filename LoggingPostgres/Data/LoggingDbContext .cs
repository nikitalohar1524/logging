using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace LoggingPostgres.Data
{
    public class LoggingDbContext:DbContext
    {
        public LoggingDbContext(DbContextOptions<LoggingDbContext> options)
           : base(options)
        {
        }

        public DbSet<DbLog> DbLogs { get; set; }
    }

    public class DbLog
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string TableName { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
    }
}
