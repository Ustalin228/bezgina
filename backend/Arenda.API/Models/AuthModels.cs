using System.ComponentModel.DataAnnotations;

namespace Arenda.API.Models
{
    // РЕГИСТРАЦИЯ
    public class RegisterRequest
    {
        [Required(ErrorMessage = "Введите логин")]
        [MinLength(3, ErrorMessage = "Логин должен содержать минимум 3 символа")]
        public string Login { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите пароль")]
        [MinLength(6, ErrorMessage = "Пароль должен содержать минимум 6 символов")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите email")]
        [EmailAddress(ErrorMessage = "Некорректный формат email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите номер телефона")]
        [Phone(ErrorMessage = "Некорректный номер телефона")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите имя")]
        [MinLength(2, ErrorMessage = "Имя должно содержать минимум 2 символа")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите фамилию")]
        [MinLength(2, ErrorMessage = "Фамилия должна содержать минимум 2 символа")]
        public string LastName { get; set; } = string.Empty;

        public bool IsLandlord { get; set; } // true - арендодатель, false - арендатор
    }

    // ВХОД
    public class LoginRequest
    {
        [Required(ErrorMessage = "Введите логин")]
        public string Login { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите пароль")]
        public string Password { get; set; } = string.Empty;
    }

    // ОТВЕТ С ТОКЕНОМ
    public class AuthResponse
    {
        public int UserId { get; set; }

        public string Token { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public bool IsLandlord { get; set; }
    }

    // ДАННЫЕ ПОЛЬЗОВАТЕЛЯ БЕЗ ПАРОЛЯ
    public class UserDto
    {
        public int Id { get; set; }

        public string Login { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;
    }

    // ВОССТАНОВЛЕНИЕ ПАРОЛЯ
    public class ForgotPasswordRequest
    {
        [Required(ErrorMessage = "Введите email")]
        [EmailAddress(ErrorMessage = "Некорректный формат email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите логин")]
        public string Login { get; set; } = string.Empty;
    }
}