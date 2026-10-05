using ExpenseTrackerApi.DTO_s;

namespace ExpenseTrackerApi.Interface
{
    public interface IExpenseService
    {
        Task<int> CreatExpenseAsync(CreateExpenseRequest createExpense, int userId);
    }
}
