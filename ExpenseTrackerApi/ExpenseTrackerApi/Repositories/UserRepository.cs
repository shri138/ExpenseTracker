using ExpenseTrackerApi.Interface;
using ExpenseTrackerApi.Models;
using MySql.Data.MySqlClient;
using System.Data;

namespace ExpenseTrackerApi.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connection;

        public UserRepository(IConfiguration configuration)
        {
            _connection = configuration.GetConnectionString("AppConnDb");

        }
        public async Task<int> CreateAsync(User user)
        {
            const string query = @"INSERT INTO users_tbl (UserName, PasswordHash, Role) VALUES (@UserName, @PasswordHash, @Role); SELECT LAST_INSERT_ID();";

            using var connection = new MySqlConnection(_connection);
            await connection.OpenAsync();
            using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserName",user.UserName);
            command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            command.Parameters.AddWithValue("@Role", user.Role);

            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            const string query = @"SELECT * FROM users_tbl WHERE UserName = @UserName LIMIT 1";

            using var connection = new MySqlConnection(_connection);

            await connection.OpenAsync();

            using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserName", username);

           using var reader = await command.ExecuteReaderAsync();

            if(!await reader.ReadAsync())
            {
                return null;
            }

            return new User()
            {
                Id = reader.GetInt32("Id"),
                UserName = reader.GetString("UserName"),
                PasswordHash = reader.GetString("PasswordHash"),
                Role = reader.GetString("Role")
            };
            
        }
    }
}
