# WT-12 · Авторизация и валидация в Razor Pages

FlightApp — учёт авиарейсов, авиакомпаний и самолётов. В WT‑12 добавлены вход с проверкой учётных данных в PostgreSQL, сессия ASP.NET Core, личный кабинет и выход. Сервер проверяет форму через Data Annotations и `ModelState` до запроса к таблице `Users`. В столбце `Users.Password` хранится хеш ASP.NET Core PasswordHasher. Сессия хранит логин и истекает после 30 минут бездействия.

## Запуск с Docker Compose

Создайте рядом с `compose.yaml` файл `.env` со строкой `POSTGRES_PASSWORD=ваш_локальный_пароль`. Выполните в PowerShell:

```powershell
docker compose up --build -d
docker compose logs web
Get-Content -Raw Data/SeedDemoUser.sql | docker compose exec -T db psql -v ON_ERROR_STOP=1 -U postgres -d wt_lab8
```

При старте веб-контейнер применяет миграции EF Core. Запускайте команду с `psql` после старта веб-приложения. Откройте [форму входа](http://localhost:10000/Login) и войдите как `student` с паролем `1234`. Скрипт добавляет эту учётную запись для локальной демонстрации и допускает повторный запуск.

## Запуск с .NET 8 и существующей БД WT-8

По умолчанию приложение подключается к PostgreSQL на `localhost:5432` с базой `wt_lab8` и пользователем `postgres`. Задайте пароль через `PGPASSWORD` или переопределите подключение через `ConnectionStrings__DefaultConnection` либо `DATABASE_URL`.

```powershell
dotnet restore
dotnet ef database update
psql -v ON_ERROR_STOP=1 -h localhost -U postgres -d wt_lab8 -f Data/SeedDemoUser.sql
dotnet run --no-launch-profile
```

Если инструмент EF Core отсутствует, установите его командой `dotnet tool install --global dotnet-ef --version 8.0.11`. Для отдельной учебной БД те же миграции создают базовую схему и добавляют демонстрационные рейсы. Откройте [форму входа](http://localhost:10001/Login). Порт можно задать переменной `PORT`.

## Проверка

| Действие | Ожидаемый результат |
| --- | --- |
| Открыть `/Profile` без сессии | Перенаправление на `/Login` |
| Отправить пустую форму | «Введите логин», «Введите пароль» |
| Ввести `ab` и `123` | Сообщения о допустимой длине обоих полей |
| Ввести `student` и `9999` | «Неверный логин или пароль.» |
| Ввести `student` и `1234` | Переход на `/Profile`, отображается `student` |
| Нажать «Выйти», снова открыть `/Profile` | Оба запроса приводят к `/Login` |

Структуру таблицы и тестовую запись можно проверить в `psql`:

```sql
\d "Users"
SELECT "Id", "Login", length("Password") AS hash_length FROM "Users";
```
