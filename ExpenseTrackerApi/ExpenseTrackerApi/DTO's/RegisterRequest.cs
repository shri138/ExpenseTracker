namespace ExpenseTrackerApi.DTO_s
{
    public class UserRegisterRequest
    {
        public string UserName { get; set; }
        public string Password { get; set; } 
    }

    public class LoginRequest
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }
    public class LoginResponse
    {
        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string Token { get; set; } = string.Empty;
    }
}
