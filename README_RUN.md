# Arenda — исправленная сборка проекта

Проект состоит из двух частей:

- `backend/Arenda.API` — API на ASP.NET Core 8;
- `frontend/arenda` — Django-фронтенд;
- `docs/database` — SQL-скрипты PostgreSQL.

## Что исправлено

1. Удалены лишние сборочные папки `bin` и `obj`, из-за которых архив был тяжелее и мог переносить старые локальные пути другого компьютера.
2. Убраны курсовые PDF/PPTX из рабочей сборки проекта, чтобы остался именно запускаемый код.
3. Исправлен `Program.cs` бэкенда:
   - убран неправильный/дублирующий `using Microsoft.OpenApi`;
   - Swagger настроен через `Microsoft.OpenApi.Models`, совместимо со `Swashbuckle.AspNetCore 6.5.0`;
   - исправлена схема авторизации Bearer/JWT в Swagger;
   - добавлен CORS не только для `127.0.0.1:8000`, но и для `localhost:8000`;
   - добавлена проверка наличия JWT-секрета.
4. Исправлен `Arenda.API.csproj`:
   - убрана лишняя зависимость `Microsoft.AspNetCore.OpenApi`;
   - добавлена ссылка на библиотеку `Arenda.DBeaver`, чтобы решение было целостным.
5. Исправлен `appsettings.json`:
   - база по умолчанию теперь `arendadb`, а не `postgres`;
   - логин/пароль по умолчанию: `postgres/postgres` — при необходимости заменить на свои.
6. Исправлены настройки Django:
   - добавлены `ALLOWED_HOSTS = ['127.0.0.1', 'localhost']`;
   - выставлены русский язык и часовой пояс `Asia/Almaty`;
   - нормально подключена папка статики.
7. SQL-файлы в `docs/database` перекодированы в UTF-8. В исходнике они были в UTF-16, из-за чего при открытии/выполнении могли отображаться странные символы.
8. Добавлен `frontend/arenda/requirements.txt` для быстрой установки зависимостей Python.
9. Добавлены папки `wwwroot/uploads/...`, чтобы загрузка фото и аватаров не ломалась из-за отсутствия каталогов.
10. Добавлены `.bat`-скрипты в папке `scripts` для быстрого запуска.

## Что установить на Windows

1. Visual Studio Code — удобно открыть проект и редактировать файлы.
2. .NET SDK 8.0 — нужен именно SDK, а не только Runtime, потому что проект надо собирать и запускать командой `dotnet run`.
3. Python 3.10–3.12 — для Django-фронтенда. При установке обязательно поставить галочку `Add Python to PATH`.
4. PostgreSQL 15/16/17 — для базы данных. Во время установки запомнить пароль пользователя `postgres`.
5. DBeaver или pgAdmin — необязательно, но удобно для просмотра базы и выполнения SQL.

## Настройка базы данных

Открой PowerShell или CMD в папке проекта и выполни:

```powershell
createdb -U postgres -h localhost -p 5432 arendadb
psql -U postgres -h localhost -p 5432 -d arendadb -f docs/database/schema.sql
psql -U postgres -h localhost -p 5432 -d arendadb -f docs/database/indexes.sql
psql -U postgres -h localhost -p 5432 -d arendadb -f docs/database/seed.sql
```

Если пароль от PostgreSQL не `postgres`, открой файл:

```text
backend/Arenda.API/appsettings.json
```

и исправь строку:

```json
"DefaultConnection": "Host=localhost;Port=5432;Database=arendadb;Username=postgres;Password=postgres"
```

## Запуск бэкенда

Вариант 1 — через скрипт:

```powershell
scripts
un_backend.bat
```

Вариант 2 — вручную:

```powershell
cd backend\Arenda.API
dotnet restore
dotnet run --launch-profile https
```

После запуска API будет доступен здесь:

```text
https://localhost:7151/swagger
```

Если браузер ругается на сертификат, выполни один раз:

```powershell
dotnet dev-certs https --trust
```

## Запуск фронтенда

Открой второе окно PowerShell/CMD и запусти:

```powershell
scripts
un_frontend.bat
```

Или вручную:

```powershell
cd frontend\arenda
py -m venv venv
.\venv\Scripts\python.exe -m pip install -r requirements.txt
.\venv\Scripts\python.exe manage.py runserver 8000
```

Сайт будет доступен здесь:

```text
http://127.0.0.1:8000/
```

## Правильный порядок запуска

1. Запустить PostgreSQL.
2. Создать и заполнить базу `arendadb`.
3. Запустить бэкенд `https://localhost:7151`.
4. Запустить фронтенд `http://127.0.0.1:8000`.
5. Открыть сайт в браузере.

## Частые проблемы

### `dotnet` не является внутренней или внешней командой

Не установлен .NET SDK 8.0 или он не добавился в PATH. Переустанови SDK и перезапусти терминал.

### `py` или `python` не найден

Python не установлен или не добавлен в PATH. Переустанови Python с галочкой `Add Python to PATH`.

### `psql` или `createdb` не найден

PostgreSQL установлен, но его папка `bin` не добавлена в PATH. Обычно она находится здесь:

```text
C:\Program Files\PostgreSQLin
```

Можно открыть CMD прямо в этой папке или добавить путь в переменные среды.

### Фронтенд открылся, но данные не грузятся

Проверь, что бэкенд запущен и открывается Swagger:

```text
https://localhost:7151/swagger
```

Также проверь строку подключения к PostgreSQL в `appsettings.json`.


## Исправление ошибки NU1605 / Npgsql

Если при запуске появляется ошибка вида:

```text
NU1605: Обнаружено понижение версии пакета Npgsql с 10.0.1 на 8.0.0
```

значит один проект требует `Npgsql 10.0.1`, а второй пытался использовать `Npgsql 8.0.0`.
В исправленной версии оба проекта используют `Npgsql 10.0.1`.

После замены проекта выполните:

```powershell
cd backend\Arenda.API
dotnet clean
dotnet restore
dotnet run --launch-profile https
```

Если остались старые временные файлы, можно удалить папки `bin` и `obj` внутри `backend\Arenda.API` и `backend\Libraries\Arenda.DBeaver`, затем снова выполнить `dotnet restore`.


## Исправления v3

- Восстановлен `DatabaseService.DataAccess`, который используют контроллеры.
- Добавлен `DatabaseService.ConnectionString` для загрузки фотографий квартир.
- Добавлен `DatabaseService.TestConnectionAsync()` для тестового контроллера.
- Добавлен пакет `BCrypt.Net-Next`, который нужен для `PasswordHelper`.
- Версия `Npgsql` выровнена до `10.0.1` во всех проектах.
