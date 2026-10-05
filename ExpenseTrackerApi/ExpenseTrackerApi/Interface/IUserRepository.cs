using ExpenseTrackerApi.Models;

namespace ExpenseTrackerApi.Interface
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);

        Task<int> CreateAsync(User user);
    }
}
