using ExpenseTrackerApi.DTO_s;

namespace ExpenseTrackerApi.Interface
{
    public interface IAuthService
    {
        Task<int> RegisterRequest(UserRegisterRequest registerRequest);
        Task<LoginResponse> LoginAsync(UserLoginRequest loginRequest);
    }
}
