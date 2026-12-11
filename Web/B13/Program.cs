using Microsoft.AspNetCore.Authentication;
using MySql.Data.MySqlClient;
using System.Data;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Настройка Cookie-аутентификации для API (без редиректов на HTML-страницы)
builder.Services.AddAuthentication("Cookies").AddCookie(options =>
{
    options.Cookie.Name = "auth_cookie";
    options.Cookie.HttpOnly = true;
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = 401;
        return Task.CompletedTask;
    };
});
builder.Services.AddAuthorization();

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();

// Строка подключения к вашей БД
string connStr = "Server=localhost;Port=3306;Database=auto_service_db;Uid=root;Pwd=root;CharSet=utf8mb4;";

// ─────────────────────────────────────────────────────────
// 1. АВТОРИЗАЦИЯ
// ─────────────────────────────────────────────────────────
app.MapPost("/api/login", async (HttpContext ctx, LoginDto dto) =>
{
    string role = null;

    // 1. Проверка встроенных пользователей
    if (dto.Login == "superadmin" && (dto.Password == "123" || dto.Password == "1234")) role = "Супер Админ";
    else if (dto.Login == "admin" && (dto.Password == "123" || dto.Password == "1234")) role = "Админ";
    else if (dto.Login == "user" && (dto.Password == "123" || dto.Password == "1234")) role = "Пользователь";
    else
    {
        // 2. Проверка в БД
        using var conn = new MySqlConnection(connStr);
        await conn.OpenAsync();
        using var cmd = new MySqlCommand("SELECT Hash, Salt, Role FROM Users WHERE Login=@l", conn);
        cmd.Parameters.AddWithValue("@l", dto.Login);
        using var r = await cmd.ExecuteReaderAsync();

        if (await r.ReadAsync())
        {
            string hash = r.GetString("Hash");
            string salt = r.GetString("Salt");
            if (PasswordHasher.Verify(dto.Password, hash, salt))
                role = r.GetString("Role");
        }
    }

    if (role == null) return Results.Unauthorized();

    var claims = new[] {
        new Claim(ClaimTypes.NameIdentifier, dto.Login),
        new Claim(ClaimTypes.Role, role)
    };
    await ctx.SignInAsync("Cookies", new ClaimsPrincipal(new ClaimsIdentity(claims, "Cookies")));

    return Results.Ok(new { login = dto.Login, role });
});

app.MapPost("/api/logout", async (HttpContext ctx) => { await ctx.SignOutAsync("Cookies"); return Results.Ok(); });

// ─────────────────────────────────────────────────────────
// 2. ЗАДАЧИ (Доступно всем авторизованным)
// ─────────────────────────────────────────────────────────
app.MapGet("/api/tasks", async (ClaimsPrincipal user) =>
{
    var login = user.FindFirstValue(ClaimTypes.NameIdentifier);
    using var conn = new MySqlConnection(connStr);
    await conn.OpenAsync();

    using var cmd = new MySqlCommand("SELECT Id, Text FROM Tasks WHERE Login=@l ORDER BY Id", conn);
    cmd.Parameters.AddWithValue("@l", login);

    var list = new List<object>();
    using var r = await cmd.ExecuteReaderAsync();
    while (await r.ReadAsync())
        list.Add(new { id = r["Id"], text = r["Text"] });

    return Results.Ok(list);
}).RequireAuthorization();

app.MapPost("/api/tasks", async (ClaimsPrincipal user, TaskCreateDto dto) =>
{
    var login = user.FindFirstValue(ClaimTypes.NameIdentifier);
    if (string.IsNullOrWhiteSpace(dto.Text)) return Results.BadRequest("Текст задачи пуст");

    using var conn = new MySqlConnection(connStr);
    await conn.OpenAsync();
    using var cmd = new MySqlCommand("INSERT INTO Tasks (Login, Text) VALUES (@l, @t)", conn);
    cmd.Parameters.AddWithValue("@l", login);
    cmd.Parameters.AddWithValue("@t", dto.Text.Trim());
    await cmd.ExecuteNonQueryAsync();

    return Results.Ok();
}).RequireAuthorization();

app.MapDelete("/api/tasks/{id}", async (ClaimsPrincipal user, int id) =>
{
    var login = user.FindFirstValue(ClaimTypes.NameIdentifier);
    using var conn = new MySqlConnection(connStr);
    await conn.OpenAsync();

    using var cmd = new MySqlCommand("DELETE FROM Tasks WHERE Id=@id AND Login=@l", conn);
    cmd.Parameters.AddWithValue("@id", id);
    cmd.Parameters.AddWithValue("@l", login);

    return await cmd.ExecuteNonQueryAsync() > 0 ? Results.Ok() : Results.NotFound();
}).RequireAuthorization();

// ─────────────────────────────────────────────────────────
// 3. УПРАВЛЕНИЕ ПОЛЬЗОВАТЕЛЯМИ (Только Админ и Супер Админ)
// ─────────────────────────────────────────────────────────
app.MapGet("/api/users", async (ClaimsPrincipal user) =>
{
    var role = user.FindFirstValue(ClaimTypes.Role);
    string targetRole = role switch
    {
        "Супер Админ" => "Админ",
        "Админ" => "Пользователь",
        _ => null
    };
    if (targetRole == null) return Results.Forbid();

    using var conn = new MySqlConnection(connStr);
    await conn.OpenAsync();
    using var cmd = new MySqlCommand("SELECT Login, Role FROM Users WHERE Role=@r ORDER BY Login", conn);
    cmd.Parameters.AddWithValue("@r", targetRole);

    var list = new List<object>();
    using var r = await cmd.ExecuteReaderAsync();
    while (await r.ReadAsync())
        list.Add(new { login = r["Login"], role = r["Role"] });

    return Results.Ok(list);
}).RequireAuthorization();

app.MapPost("/api/users", async (ClaimsPrincipal user, UserCreateDto dto) =>
{
    var role = user.FindFirstValue(ClaimTypes.Role);
    string targetRole = role switch
    {
        "Супер Админ" => "Админ",
        "Админ" => "Пользователь",
        _ => null
    };
    if (targetRole == null) return Results.Forbid();

    if (dto.Login.Length < 3 || dto.Password.Length < 4)
        return Results.BadRequest("Логин от 3 символов, пароль от 4.");

    if (dto.Login == "admin" || dto.Login == "superadmin" || dto.Login == "user")
        return Results.BadRequest("Этот логин зарезервирован.");

    using var conn = new MySqlConnection(connStr);
    await conn.OpenAsync();

    // Проверка на существование
    using var checkCmd = new MySqlCommand("SELECT COUNT(*) FROM Users WHERE Login=@l", conn);
    checkCmd.Parameters.AddWithValue("@l", dto.Login);
    if (Convert.ToInt32(await checkCmd.ExecuteScalarAsync()) > 0)
        return Results.BadRequest("Этот логин уже занят.");

    var salt = PasswordHasher.GenerateSalt();
    var hash = PasswordHasher.Hash(dto.Password, salt);

    using var cmd = new MySqlCommand("INSERT INTO Users (Login, Hash, Salt, Role) VALUES (@l, @h, @s, @r)", conn);
    cmd.Parameters.AddWithValue("@l", dto.Login);
    cmd.Parameters.AddWithValue("@h", hash);
    cmd.Parameters.AddWithValue("@s", salt);
    cmd.Parameters.AddWithValue("@r", targetRole);

    await cmd.ExecuteNonQueryAsync();
    return Results.Ok();
}).RequireAuthorization();

app.MapPut("/api/users/{login}", async (ClaimsPrincipal user, string login, UserUpdateDto dto) =>
{
    var role = user.FindFirstValue(ClaimTypes.Role);
    if (role != "Супер Админ" && role != "Админ") return Results.Forbid();
    if (login == "admin" || login == "superadmin" || login == "user") return Results.BadRequest("Встроенных пользователей нельзя изменить.");
    if (dto.Password.Length < 4) return Results.BadRequest("Пароль от 4 символов.");

    // Супер Админ может менять роли, обычный Админ - нет
    string newRole = role == "Супер Админ" ? dto.Role : "Пользователь";

    var salt = PasswordHasher.GenerateSalt();
    var hash = PasswordHasher.Hash(dto.Password, salt);

    using var conn = new MySqlConnection(connStr);
    await conn.OpenAsync();
    using var cmd = new MySqlCommand("UPDATE Users SET Hash=@h, Salt=@s, Role=@r WHERE Login=@l", conn);
    cmd.Parameters.AddWithValue("@h", hash);
    cmd.Parameters.AddWithValue("@s", salt);
    cmd.Parameters.AddWithValue("@r", newRole);
    cmd.Parameters.AddWithValue("@l", login);

    return await cmd.ExecuteNonQueryAsync() > 0 ? Results.Ok() : Results.NotFound();
}).RequireAuthorization();

app.MapDelete("/api/users/{login}", async (ClaimsPrincipal user, string login) =>
{
    var role = user.FindFirstValue(ClaimTypes.Role);
    string targetRole = role switch
    {
        "Супер Админ" => "Админ",
        "Админ" => "Пользователь",
        _ => null
    };
    if (targetRole == null) return Results.Forbid();
    if (login == "admin" || login == "superadmin" || login == "user") return Results.BadRequest("Встроенных пользователей нельзя удалить.");

    using var conn = new MySqlConnection(connStr);
    await conn.OpenAsync();

    // Удаляем строго в рамках своей роли (Админ не может удалить Админа и т.д.)
    using var cmd = new MySqlCommand("DELETE FROM Users WHERE Login=@l AND Role=@r", conn);
    cmd.Parameters.AddWithValue("@l", login);
    cmd.Parameters.AddWithValue("@r", targetRole);

    return await cmd.ExecuteNonQueryAsync() > 0 ? Results.Ok() : Results.NotFound();
}).RequireAuthorization();

app.Run();

// ─────────────────────────────────────────────────────────
// DTO (Модели данных для запросов)
// ─────────────────────────────────────────────────────────
record LoginDto(string Login, string Password);
record TaskCreateDto(string Text);
record UserCreateDto(string Login, string Password);
record UserUpdateDto(string Password, string Role);

// ─────────────────────────────────────────────────────────
// PasswordHasher (Внутренний класс, как в вашем проекте)
// ─────────────────────────────────────────────────────────
public static class PasswordHasher
{
    public static string GenerateSalt()
    {
        byte[] bytes = new byte[16];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(bytes);
        }
        return Convert.ToBase64String(bytes);
    }

    public static string Hash(string password, string salt)
    {
        using (var sha = SHA256.Create())
        {
            var bytes = Encoding.UTF8.GetBytes(password + salt);
            return Convert.ToBase64String(sha.ComputeHash(bytes));
        }
    }

    public static bool Verify(string password, string hash, string salt)
    {
        return Hash(password, salt) == hash;
    }
}