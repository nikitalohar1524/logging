using LoggingPostgres.Data;

namespace LoggingPostgres.Service
{
    public class UserService
    {
        private readonly AppDbContext _mainDb;
        private readonly LoggingDbContext _logDb;

        public UserService(AppDbContext mainDb, LoggingDbContext logDb)
        {
            _mainDb = mainDb;
            _logDb = logDb;
        }

        public async Task AddUserAsync(User user)
        {
            _mainDb.UserData.Add(user);
            await _mainDb.SaveChangesAsync();

            _logDb.DbLogs.Add(new DbLog
            {
                Timestamp = DateTime.UtcNow,
                Action = "Add User",
                UserName = user.name
               
            });
            await _logDb.SaveChangesAsync();
        }

    }
}
