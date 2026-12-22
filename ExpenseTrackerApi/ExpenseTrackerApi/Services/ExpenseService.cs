using ExpenseTrackerApi.DTO_s;
using ExpenseTrackerApi.Interface;
using ExpenseTrackerApi.Models;
using Org.BouncyCastle.Asn1.Esf;
using Org.BouncyCastle.Asn1.Ocsp;

namespace ExpenseTrackerApi.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository _expenseRepository;
        public ExpenseService(IExpenseRepository expenseRepository)
        {
            _expenseRepository = expenseRepository;
        }
        public async Task<int> CreatExpenseAsync(CreateExpenseRequest request, int userId)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                throw new ArgumentException("Title is required.");
            }
            
            if (request.Amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(request.Category))
            {
                throw new ArgumentException("Category is required.");
            }

            Expense expense = new Expense()
            {
                Title = request.Title,
                Amount = request.Amount,
                Category = request.Category,
                UserId = userId,
                Date = request.Date,
            };

            return await _expenseRepository.CreateExpenseAsync(expense);
        }
    }
}
