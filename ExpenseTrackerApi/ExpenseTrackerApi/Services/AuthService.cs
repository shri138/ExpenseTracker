using ExpenseTrackerApi.DTO_s;
using ExpenseTrackerApi.Interface;
using ExpenseTrackerApi.Models;
using ExpenseTrackerApi.Security;

namespace ExpenseTrackerApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly PasswordService _passwordService;
        private readonly JwtTokenService _jwtTokenService;

        public AuthService(IUserRepository userRepository, PasswordService passwordService, JwtTokenService jwtToken)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _jwtTokenService = jwtToken;
        }
        public async Task<LoginResponse> LoginAsync(UserLoginRequest loginRequest)
        {
            var user = await _userRepository.GetByUsernameAsync(loginRequest.UserName);

            if (user == null)
            {
                return null;
            }

            var passValid = _passwordService.VerifyPassword(user, loginRequest.Password, user.PasswordHash);

            if(!passValid)
            {
                return null;
            }

            var token = _jwtTokenService.GenerateToken(user);

            return new LoginResponse
            {
                UserId = user.Id,
                Username = user.UserName,
                Role = user.Role,
                Token = token,
            };
        }

        public async Task<int> RegisterRequest(UserRegisterRequest registerRequest)
        {
            if (string.IsNullOrWhiteSpace(registerRequest.UserName))
            {
                throw new AggregateException("username is required");
            }
            if (string.IsNullOrWhiteSpace(registerRequest.Password))
            {
                throw new AggregateException("Password is required");
            }
            if (registerRequest.Password.Length < 6)
            {
                throw new AggregateException("Password must contain at least 6 charachters");
            }

            var existingUser = await _userRepository.GetByUsernameAsync(registerRequest.UserName);

            if (existingUser != null)
            {
                throw new ArgumentException("Username already exists");
            }

            var user = new User
            {
                UserName = registerRequest.UserName,
                Role = "User"
            };

            user.PasswordHash = _passwordService.HashPassword(user, registerRequest.Password);

            return await _userRepository.CreateAsync(user);
        }
    }
}
