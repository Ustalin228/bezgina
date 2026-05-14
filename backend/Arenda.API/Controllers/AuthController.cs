using Arenda.API.Models;
using Arenda.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace Arenda.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly DatabaseService _dbService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(UserService userService, DatabaseService dbService, ILogger<AuthController> logger)
        {
            _userService = userService;
            _dbService = dbService;
            _logger = logger;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Register failed: invalid model state");

                    return BadRequest(new
                    {
                        message = "Некорректные данные при регистрации",
                        errors = ModelState
                    });
                }

                var result = await _userService.RegisterAsync(request);

                _logger.LogInformation("User registered: {Login}", request.Login);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Register failed for login {Login}", request.Login);

                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Login failed: invalid model state");

                    return BadRequest(new
                    {
                        message = "Введите логин и пароль",
                        errors = ModelState
                    });
                }

                var result = await _userService.LoginAsync(request);

                _logger.LogInformation("User logged in: {Login}", request.Login);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Login failed for login {Login}", request.Login);

                return Unauthorized(new
                {
                    message = "Неверный логин или пароль"
                });
            }
        }

        // GET: api/auth/me
        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");

                if (userIdClaim == null)
                {
                    _logger.LogWarning("Me endpoint called without user id claim");

                    return Unauthorized(new
                    {
                        message = "Токен не найден"
                    });
                }

                if (!int.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("Me endpoint has invalid user id claim: {ClaimValue}", userIdClaim.Value);

                    return Unauthorized(new
                    {
                        message = "Неверный токен"
                    });
                }

                var user = await _userService.GetUserByIdAsync(userId);

                if (user == null)
                {
                    return NotFound(new
                    {
                        message = "Пользователь не найден"
                    });
                }

                var isLandlordClaim = User.FindFirst("isLandlord")?.Value;
                var isLandlord = bool.TryParse(isLandlordClaim, out var landlordFlag) && landlordFlag;

                return Ok(new
                {
                    user.Id,
                    user.Login,
                    user.Email,
                    user.Phone,
                    user.FirstName,
                    user.LastName,
                    IsLandlord = isLandlord
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Me endpoint");

                return BadRequest(new
                {
                    message = "Ошибка при получении профиля"
                });
            }
        }

        // POST: api/auth/forgot-password
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("ForgotPassword failed: invalid model state");

                    return BadRequest(new
                    {
                        message = "Некорректные данные для восстановления пароля",
                        errors = ModelState
                    });
                }

                _logger.LogInformation("ForgotPassword requested for login {Login}", request.Login);

                using var reader = await _dbService.DataAccess.GetUserByLoginAsync(request.Login, request.Email);

                if (!await reader.ReadAsync())
                {
                    return NotFound(new
                    {
                        message = "Пользователь не найден"
                    });
                }

                await reader.CloseAsync();

                return Ok(new
                {
                    message = "Если пользователь найден, на указанный email будет отправлена инструкция для восстановления пароля."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ForgotPassword failed for login {Login}", request.Login);

                return BadRequest(new
                {
                    message = "Ошибка при обработке запроса"
                });
            }
        }
    }
}