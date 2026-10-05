using ExpenseTrackerApi.DTO_s;
using ExpenseTrackerApi.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterRequest registerRequest)
        {
            if(registerRequest == null)
            {
                return BadRequest("Invalid paylaod");
            }
            if (string.IsNullOrWhiteSpace(registerRequest.UserName))
            {
                return BadRequest("UserName");
            }
            if(string.IsNullOrWhiteSpace(registerRequest.Password))
            {
                return BadRequest("Password");
            }
            if(registerRequest.Password.Length < 6)
            {
                return BadRequest("Password lenght is too small");
            }

            try
            {
                var userId = await _authService.RegisterRequest(registerRequest);

                return Ok(new
                {
                    userId,
                    message = "User register,successfully"
                });

            }
            catch(Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginRequest loginRequest)
        {
            if (loginRequest == null)
            {
                return BadRequest("Invalid paylaod");
            }
            if (string.IsNullOrWhiteSpace(loginRequest.UserName))
            {
                return BadRequest("UserName");
            }
            if (string.IsNullOrWhiteSpace(loginRequest.Password))
            {
                return BadRequest("Password");
            }

            var result = await _authService.LoginAsync(loginRequest);

            if(result == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid username or password"
                });
            }

            return Ok(result);

        }
    }
}
