using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MovieCatalog.Models;
using MovieCatalog.Services;

namespace MovieCatalog.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly JwtService _jwt;
        private readonly ILogger<AuthController> _logger;

        public AuthController(UserService userService, JwtService jwt, ILogger<AuthController> logger)
        {
            _userService = userService;
            _jwt = jwt;
            _logger = logger;
        }

        // POST /api/auth/register
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest model)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Registration failed, invalid model state");
                return BadRequest(ModelState);
            }

            var user = _userService.Register(model.Username, model.Email, model.Password);

            if (user == null)
            {
                _logger.LogWarning("Registration failed, username/email already exists: {Username}", model.Username);
                return BadRequest(new { message = "Username or email already exists" });
            }

            _logger.LogInformation("User registered: {Username}", model.Username);
            return Ok(new { message = "Registered", username = user.Username, email = user.Email });
        }

        // POST /api/auth/login
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest model)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Login failed, invalid model state");
                return BadRequest(ModelState);
            }

            var user = _userService.ValidateUser(model.Username, model.Password);

            if (user == null)
            {
                _logger.LogWarning("Failed login attempt for username: {Username}", model.Username);
                return Unauthorized(new { message = "Invalid username or password" });
            }

            var token = _jwt.GenerateToken(model.Username);
            _logger.LogInformation("User logged in: {Username}", model.Username);

            return Ok(new LoginResponse
            {
                Token = token,
                Username = user.Username,
                Email = user.Email
            });
        }

        // GET /api/auth/profile
        [Authorize]
        [HttpGet("profile")]
        public IActionResult Profile()
        {
            var username = User.Identity?.Name;

            if (username == null)
            {
                _logger.LogWarning("Profile access unauthorized");
                return Unauthorized();
            }

            var user = _userService.GetUser(username);

            if (user == null)
            {
                _logger.LogWarning("Profile not found for username: {Username}", username);
                return NotFound();
            }

            _logger.LogInformation("Profile accessed: {Username}", username);
            return Ok(new
            {
                username = user.Username,
                email = user.Email
            });
        }
    }
}
