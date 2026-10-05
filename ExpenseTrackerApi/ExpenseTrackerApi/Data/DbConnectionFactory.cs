using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace ExpenseTrackerApi.Data
{
    public class DbConnectionFactory
    {
        private readonly IConfiguration _configuration;

        public DbConnectionFactory(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public MySqlConnection CreateConnection()
        {
            var connectionString = _configuration.GetConnectionString("AppConnDb");
            return new MySqlConnection(connectionString);
        }
    }
}
