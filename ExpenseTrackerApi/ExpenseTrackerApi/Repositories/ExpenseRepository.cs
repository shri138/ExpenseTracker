using ExpenseTrackerApi.Data;
using ExpenseTrackerApi.Interface;
using ExpenseTrackerApi.Models;
using MySql.Data.MySqlClient;

namespace ExpenseTrackerApi.Repositories
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly DbConnectionFactory _dbConnectionFactory;
        public ExpenseRepository(DbConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }
        public async Task<int> CreateExpenseAsync(Expense expense)
        {
            const string query = @"INSERT INTO expenses_tbl (Title, Amount, Category, Date, UserId) VALUES(@Title, @Amount, @Categoy, @Date, @UserId); SELECT LAST_INSERT_ID();";

            using var connection = _dbConnectionFactory.CreateConnection();
            await connection.OpenAsync();

            using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@Title",expense.Title);
            command.Parameters.AddWithValue("@Amount",expense.Amount);
            command.Parameters.AddWithValue("@Categoy", expense.Category);
            command.Parameters.AddWithValue("@Date", expense.Date);
            command.Parameters.AddWithValue("@UserId", expense.UserId);

            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }
    }
}
