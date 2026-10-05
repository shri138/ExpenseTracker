namespace ExpenseTrackerApi.DTO_s
{
    public class CreateExpenseRequest
    {
        public string Title { get; set; }
        public Decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public int UserId { get; set; }
    }
}
