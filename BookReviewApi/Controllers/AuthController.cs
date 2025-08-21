using BookReviewApi.Application;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewApi.Controllers
{
    /// <summary>
    /// Handles user authentication (signup, login).
    /// </summary>
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Registers a new user and returns a JWT token.
        /// </summary>
        /// <param name="req">Signup request containing email, password, and name.</param>
        /// <returns>JWT token if successful.</returns>
        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] SignupRequest req)
        {
            try
            {
                var token = await _authService.SignupAsync(req.Email, req.Password, req.Name);
                return Ok(new { token });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Authenticates a user and returns a JWT token.
        /// </summary>
        /// <param name="req">Login request containing email and password.</param>
        /// <returns>JWT token if successful.</returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            try
            {
                var token = await _authService.LoginAsync(req.Email, req.Password);
                return Ok(new { token });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }

    /// <summary>
    /// Signup request model.
    /// </summary>
    public class SignupRequest
    {
        /// <summary>Email address of the user.</summary>
        public string Email { get; set; }
        /// <summary>Password for the account.</summary>
        public string Password { get; set; }
        /// <summary>Name of the user.</summary>
        public string Name { get; set; }
    }
    /// <summary>
    /// Login request model.
    /// </summary>
    public class LoginRequest
    {
        /// <summary>Email address of the user.</summary>
        public string Email { get; set; }
        /// <summary>Password for the account.</summary>
        public string Password { get; set; }
    }
}
