using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using MovieCatalog.Services;

namespace MovieCatalog.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserService _userService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(UserService userService, ILogger<AccountController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        // GET /Account/Login
        public IActionResult Login(string? returnUrl = null)
        {
            _logger.LogInformation("Login view accessed");
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST /Account/Login
        [HttpPost]
        public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
        {
            var user = _userService.ValidateUser(username, password);

            if (user == null)
            {
                _logger.LogWarning("Failed login attempt for username: {Username}", username);
                ViewBag.Error = "Invalid username or password";
                ViewData["ReturnUrl"] = returnUrl;
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(1)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            _logger.LogInformation("User logged in: {Username}", username);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Movies");
        }

        // GET /Account/Register
        public IActionResult Register()
        {
            _logger.LogInformation("Register view accessed");
            return View();
        }

        // POST /Account/Register
        [HttpPost]
        public IActionResult Register(string username, string email, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                _logger.LogWarning("Registration failed, passwords dont match username: {Username}", username);
                ViewBag.Error = "Passwords do not match";
                return View();
            }

            var user = _userService.Register(username, email, password);

            if (user == null)
            {
                _logger.LogWarning("Registration failed, username/email already exists: {Username}", username);
                ViewBag.Error = "Username or email already exists";
                return View();
            }

            _logger.LogInformation("User registered: {Username}", username);
            ViewBag.Success = "Registration successful! Please login.";
            return RedirectToAction("Login");
        }

        // GET /Account/Logout
        public async Task<IActionResult> Logout()
        {
            var username = User.Identity?.Name;
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            _logger.LogInformation("User logged out: {Username}", username);
            return RedirectToAction("Index", "Movies");
        }
    }
}
