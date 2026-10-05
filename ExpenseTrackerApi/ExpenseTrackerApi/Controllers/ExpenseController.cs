using ExpenseTrackerApi.DTO_s;
using ExpenseTrackerApi.Hubs;
using ExpenseTrackerApi.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace ExpenseTrackerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExpenseController : ControllerBase
    {
        private readonly IExpenseService _expenseService;
        private readonly IHubContext<ExpenseHub> _hubContext;
        public ExpenseController(IExpenseService expenseService, IHubContext<ExpenseHub> hubContext)
        {
            _expenseService = expenseService;
            _hubContext = hubContext;
        }
        [HttpPost]
        public async Task<IActionResult> CreateExpense([FromBody] CreateExpenseRequest expenseRequest)
        {
            if (expenseRequest == null)
            {
                return BadRequest("Invalid payload");
            }
            if (string.IsNullOrWhiteSpace(expenseRequest.Title))
            {
                return BadRequest("Title should not be empty");
            }
            if (string.IsNullOrWhiteSpace(expenseRequest.Category))
            {
                return BadRequest("Category should not be empty");
            }
            if (expenseRequest.Amount <= 0)
            {
                return BadRequest("Amount should greater than 0");
            }
            if (expenseRequest.Date <= DateTime.MinValue)
            {
                return BadRequest("Invalid date");
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
            {
                return Unauthorized();
            }

            var userId = int.Parse(userIdClaim.Value);

            var expenseId = await _expenseService.CreatExpenseAsync(expenseRequest, userId);

            await _hubContext.Clients.User(userId.ToString()).SendAsync("ReceiveMessage", expenseId);

            await _hubContext.Clients.All.SendAsync("ReceiveMessage", expenseId);

            return Ok(new { id = expenseId, message = "Expense created successfully" });
        }
    }
}
