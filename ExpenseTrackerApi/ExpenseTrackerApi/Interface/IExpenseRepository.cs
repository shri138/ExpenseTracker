using ExpenseTrackerApi.Models;

namespace ExpenseTrackerApi.Interface
{
    public interface IExpenseRepository
    {
        Task<int> CreateExpenseAsync(Expense expense);
    }
}
