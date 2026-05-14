## 1. `backend/Arenda.API/Models/AuthModels.cs`
### Что изменено

В моделях авторизации была усилена валидация данных.

### Было

Проверки были простые:

```csharp
[Required]
[MinLength(3)]
public string Login { get; set; }
```

### Стало

Добавлены понятные сообщения об ошибках и значения по умолчанию:

```csharp
[Required(ErrorMessage = "Введите логин")]
[MinLength(3, ErrorMessage = "Логин должен содержать минимум 3 символа")]
public string Login { get; set; } = string.Empty;
```

### Изменения по полям
#### `Login`

Добавлено:

```csharp
[Required(ErrorMessage = "Введите логин")]
[MinLength(3, ErrorMessage = "Логин должен содержать минимум 3 символа")]
```

#### `Password`

Добавлено:

```csharp
[Required(ErrorMessage = "Введите пароль")]
[MinLength(6, ErrorMessage = "Пароль должен содержать минимум 6 символов")]
```

#### `Email`

Добавлено:

```csharp
[Required(ErrorMessage = "Введите email")]
[EmailAddress(ErrorMessage = "Некорректный формат email")]
```

#### `Phone`

Добавлено:

```csharp
[Required(ErrorMessage = "Введите номер телефона")]
[Phone(ErrorMessage = "Некорректный номер телефона")]
```

#### `FirstName`

Добавлено:

```csharp
[Required(ErrorMessage = "Введите имя")]
[MinLength(2, ErrorMessage = "Имя должно содержать минимум 2 символа")]
```

#### `LastName`

Добавлено:

```csharp
[Required(ErrorMessage = "Введите фамилию")]
[MinLength(2, ErrorMessage = "Фамилия должна содержать минимум 2 символа")]
```

### Также изменено

Во все строковые свойства добавлено:

```csharp
= string.Empty;
```

Например:

```csharp
public string Email { get; set; } = string.Empty;
```

Это сделано, чтобы убрать предупреждения C# о возможных `null`-значениях.

### В `ForgotPasswordRequest`
### Было

```csharp
public string Email { get; set; }
public string Login { get; set; }
```

### Стало

Добавлена валидация:

```csharp
[Required(ErrorMessage = "Введите email")]
[EmailAddress(ErrorMessage = "Некорректный формат email")]
public string Email { get; set; } = string.Empty;

[Required(ErrorMessage = "Введите логин")]
public string Login { get; set; } = string.Empty;
```

## 2. `backend/Arenda.API/Controllers/AuthController.cs`

### Что изменено

В контроллер авторизации добавлено логирование и улучшена обработка ошибок.

### Добавлено поле логгера

```csharp
private readonly ILogger<AuthController> _logger;
```

### Изменён конструктор
### Было

```csharp
public AuthController(UserService userService, DatabaseService dbService)
```

### Стало

```csharp
public AuthController(
    UserService userService,
    DatabaseService dbService,
    ILogger<AuthController> logger)
```

И добавлено присваивание:

```csharp
_logger = logger;
```

## 3. Изменения в методе `Register`
### Добавлено логирование ошибки валидации

```csharp
_logger.LogWarning("Register failed: invalid model state");
```

### Изменено сообщение при неправильных данных
### Было

```csharp
message = "Не все поля заполнены"
```

### Стало

```csharp
message = "Некорректные данные при регистрации"
```

### Добавлено логирование успешной регистрации

```csharp
_logger.LogInformation("User registered: {Login}", request.Login);
```

### Добавлено логирование ошибки регистрации

```csharp
_logger.LogWarning(ex, "Register failed for login {Login}", request.Login);
```

## 4. Изменения в методе `Login`
### Добавлено логирование ошибки валидации

```csharp
_logger.LogWarning("Login failed: invalid model state");
```

### Добавлен возврат ошибок модели

```csharp
errors = ModelState
```

### Добавлено логирование успешного входа

```csharp
_logger.LogInformation("User logged in: {Login}", request.Login);
```

### Добавлено логирование ошибки входа

```csharp
_logger.LogWarning(ex, "Login failed for login {Login}", request.Login);
```

### Ошибка входа теперь не раскрывает технические детали

Возвращается безопасное сообщение:

```csharp
message = "Неверный логин или пароль"
```

## 5. Изменения в методе `Me`
### Добавлена проверка токена

```csharp
var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
```

### Добавлена проверка отсутствия токена

```csharp
if (userIdClaim == null)
```

Возвращается:

```csharp
message = "Токен не найден"
```

### Добавлена проверка корректности id пользователя

```csharp
if (!int.TryParse(userIdClaim.Value, out var userId))
```

Возвращается:

```csharp
message = "Неверный токен"
```

### Добавлена проверка существования пользователя

```csharp
if (user == null)
```

Возвращается:

```csharp
message = "Пользователь не найден"
```

### Добавлена обработка роли арендодателя

```csharp
var isLandlordClaim = User.FindFirst("isLandlord")?.Value;
var isLandlord = bool.TryParse(isLandlordClaim, out var landlordFlag) && landlordFlag;
```

### Добавлено логирование ошибок

```csharp
_logger.LogError(ex, "Error in Me endpoint");
```

## 6. Изменения в методе `ForgotPassword`
### Было

Проверка выполнялась вручную:

```csharp
if (string.IsNullOrWhiteSpace(request.Login) || string.IsNullOrWhiteSpace(request.Email))
```

### Стало

Проверка выполняется через модель:

```csharp
if (!ModelState.IsValid)
```

### Добавлено логирование ошибки валидации

```csharp
_logger.LogWarning("ForgotPassword failed: invalid model state");
```

### Убрана небезопасная выдача старого пароля
### Было

```csharp
oldPassword = "🤡 ШУТКА 🤡"
```

### Стало

Возвращается безопасное сообщение:

```csharp
message = "Если пользователь найден, на указанный email будет отправлена инструкция для восстановления пароля."
```

### Добавлено логирование запроса восстановления пароля

```csharp
_logger.LogInformation("ForgotPassword requested for login {Login}", request.Login);
```

### Добавлено логирование ошибки восстановления

```csharp
_logger.LogError(ex, "ForgotPassword failed for login {Login}", request.Login);
```

## 7. Добавлен файл `eslint.config.mjs`

Это новый файл. Его не было в первоначальном проекте.

### Что добавлено

Добавлена настройка ESLint для проверки JavaScript-кода.

### Добавлен импорт ESLint-конфига

```javascript
import js from "@eslint/js";
```

### Добавлены исключения для служебных папок

```javascript
ignores: [
  "**/node_modules/**",
  "**/venv/**",
  "**/.venv/**",
  "**/Lib/**",
  "**/site-packages/**",
  "**/dist/**",
  "**/build/**",
  "**/bin/**",
  "**/obj/**",
  "**/.git/**",
  "**/.vs/**",
  "**/.vscode/**"
]
```

### Добавлены глобальные браузерные объекты

```javascript
console
document
window
localStorage
sessionStorage
fetch
alert
confirm
setTimeout
clearTimeout
URLSearchParams
```

### Добавлены правила ESLint

```javascript
"no-unused-vars": "warn"
"no-undef": "warn"
```


## 8. Добавлен файл `.gitignore`

Это новый файл. Его не было в первоначальном проекте.

### Добавлены исключения

Для `.NET`:

```gitignore
bin/
obj/
.vs/
```

Для Node.js:

```gitignore
node_modules/
dist/
build/
```

Для Python:

```gitignore
venv/
.venv/
__pycache__/
*.pyc
```

Для секретов:

```gitignore
.env
appsettings.Development.json
```

Для редактора:

```gitignore
.vscode/
```

Для логов:

```gitignore
*.log
```

Для системных файлов:

```gitignore
.DS_Store
Thumbs.db
```

## 9. Добавлен файл `CHANGELOG.md`

Это новый файл.
Он добавлен для фиксации изменений проекта.
Файл нужен, чтобы записывать:

```text
Добавлено
Исправлено
Изменено
```

На момент сравнения файл пустой.

## 10. Добавлены npm-зависимости

Появились файлы:

```text
package.json
package-lock.json
node_modules
```

Это связано с установкой ESLint.

### В `package.json` добавлена зависимость ESLint

Добавлена dev-зависимость:

```json
"eslint"
```

Также добавлен пакет:

```json
"@eslint/js"
```

## 11. Изменён `frontend/arenda/front/templates/register.html`

Файл изменился по сравнению с первоначальным проектом.
По смыслу изменение относится к форме регистрации.
Изменения затрагивают frontend-часть регистрации:

```text
форма регистрации
поля пользователя
обработка данных регистрации
подключение или использование JS-логики
```

## 12. Изменён `docs/database/seed.sql`

Файл изменился по сравнению с первоначальным проектом.
Изменения относятся к SQL-данным для начального заполнения базы.
Могли быть изменены или добавлены:

```text
тестовые пользователи
тестовые объявления
справочники
начальные данные проекта
```

## 13. Добавлен `frontend/arenda/db.sqlite3`

Добавлен файл:

```text
frontend/arenda/db.sqlite3
```

Файл пустой.

Это служебный файл SQLite, который мог появиться после локального запуска frontend/Django-части.

## 14. Изменились файлы сборки

После запуска `dotnet build` изменились файлы в папках:

```text
backend/Arenda.API/bin
backend/Arenda.API/obj
backend/Libraries/Arenda.DBeaver/bin
backend/Libraries/Arenda.DBeaver/obj
```

Изменились:

```text
.dll
.exe
.pdb
AssemblyInfo
staticwebassets
sourcelink
cache-файлы
```

Это не ручные изменения кода, а автоматически созданные файлы сборки.

# Самые важные изменения в коде

1. В `AuthModels.cs` добавлены подробные сообщения валидации.
2. В `AuthModels.cs` добавлены `string.Empty` для строк.
3. В `ForgotPasswordRequest` добавлены `[Required]` и `[EmailAddress]`.
4. В `AuthController.cs` добавлен `ILogger<AuthController>`.
5. В `AuthController.cs` добавлено логирование регистрации.
6. В `AuthController.cs` добавлено логирование входа.
7. В `AuthController.cs` улучшена проверка `ModelState.IsValid`.
8. В `AuthController.cs` улучшена проверка JWT-токена.
9. В `AuthController.cs` убрана небезопасная выдача пароля.
10. Добавлен `eslint.config.mjs`.
11. Добавлен `.gitignore`.
12. Добавлен `CHANGELOG.md`.
13. Добавлены npm-зависимости для ESLint.
14. Изменён `register.html`.
15. Изменён `seed.sql`.
