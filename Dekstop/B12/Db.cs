using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

public static class Db
{
    // ВНИМАНИЕ: Замените "ваш_пароль" на пароль от вашего MySQL сервера!
    private const string ConnectionString = "Server=localhost;Database=auto_service_db;Uid=root;Pwd=root;CharSet=utf8mb4;";

    public static void Init()
    {
        try
        {
            using (var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
            }
        }
        catch (Exception ex)
        {
            System.Windows.Forms.MessageBox.Show("Ошибка подключения к БД: " + ex.Message, "Критическая ошибка",
                System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
        }
    }

    public static string Login(string login, string password)
    {
        login = login.Trim();
        password = password.Trim();

        if (login == "superadmin" && (password == "123" || password == "1234")) return "Супер Админ";
        if (login == "admin" && (password == "123" || password == "1234")) return "Админ";
        if (login == "user" && (password == "123" || password == "1234")) return "Пользователь";

        using (var conn = new MySqlConnection(ConnectionString))
        {
            conn.Open();
            string query = "SELECT Hash, Salt, Role FROM Users WHERE Login = @login";
            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string hash = reader.GetString("Hash");
                        string salt = reader.GetString("Salt");
                        string role = reader.GetString("Role");

                        if (PasswordHasher.Verify(password, hash, salt)) return role;
                    }
                }
            }
        }
        return null;
    }

    public static bool Register(string login, string password) => SaveUser(login, password, "Пользователь");
    public static bool AddAdmin(string login, string password) => SaveUser(login, password, "Админ");

    private static bool SaveUser(string login, string password, string role)
    {
        login = login.Trim();
        password = password.Trim();

        if (login == "admin" || login == "superadmin" || login == "user" || UserExists(login))
            return false;

        var salt = PasswordHasher.GenerateSalt();
        var hash = PasswordHasher.Hash(password, salt);

        using (var conn = new MySqlConnection(ConnectionString))
        {
            conn.Open();
            string query = "INSERT INTO Users (Login, Hash, Salt, Role) VALUES (@login, @hash, @salt, @role)";
            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@hash", hash);
                cmd.Parameters.AddWithValue("@salt", salt);
                cmd.Parameters.AddWithValue("@role", role);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }

    private static bool UserExists(string login)
    {
        using (var conn = new MySqlConnection(ConnectionString))
        {
            conn.Open();
            string query = "SELECT COUNT(*) FROM Users WHERE Login = @login";
            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
    }

    public static string[] GetAllAdmins()
    {
        List<string> list = new List<string>();
        using (var conn = new MySqlConnection(ConnectionString))
        {
            conn.Open();
            string query = "SELECT Login FROM Users WHERE Role = 'Админ'";
            using (var cmd = new MySqlCommand(query, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read()) list.Add(reader.GetString("Login"));
            }
        }
        return list.ToArray();
    }

    public static string[] GetAllUsersOnly()
    {
        List<string> list = new List<string>();
        using (var conn = new MySqlConnection(ConnectionString))
        {
            conn.Open();
            string query = "SELECT Login FROM Users WHERE Role = 'Пользователь'";
            using (var cmd = new MySqlCommand(query, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read()) list.Add(reader.GetString("Login"));
            }
        }
        return list.ToArray();
    }

    public static List<string[]> GetAllUsersWithRoles()
    {
        List<string[]> users = new List<string[]>();
        users.Add(new string[] { "superadmin", "Супер Админ", "Скрыт (встроен)" });
        users.Add(new string[] { "admin", "Админ", "Скрыт (встроен)" });
        users.Add(new string[] { "user", "Пользователь", "Скрыт (встроен)" });

        using (var conn = new MySqlConnection(ConnectionString))
        {
            conn.Open();
            string query = "SELECT Login, Role, Hash FROM Users ORDER BY Role, Login";
            using (var cmd = new MySqlCommand(query, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    users.Add(new string[] {
                        reader.GetString("Login"),
                        reader.GetString("Role"),
                        reader.GetString("Hash")
                    });
                }
            }
        }
        return users;
    }

    public static bool RemoveUser(string login)
    {
        if (login == "superadmin" || login == "admin" || login == "user") return false;

        using (var conn = new MySqlConnection(ConnectionString))
        {
            conn.Open();
            string query = "DELETE FROM Users WHERE Login = @login";
            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }

    public static bool UpdateUser(string login, string newPassword, string newRole)
    {
        if (login == "superadmin" || login == "admin" || login == "user") return false;

        var salt = PasswordHasher.GenerateSalt();
        var hash = PasswordHasher.Hash(newPassword, salt);

        using (var conn = new MySqlConnection(ConnectionString))
        {
            conn.Open();
            string query = "UPDATE Users SET Hash = @hash, Salt = @salt, Role = @role WHERE Login = @login";
            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@hash", hash);
                cmd.Parameters.AddWithValue("@salt", salt);
                cmd.Parameters.AddWithValue("@role", newRole);
                cmd.Parameters.AddWithValue("@login", login);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }

    public static void AddTask(string login, string task)
    {
        using (var conn = new MySqlConnection(ConnectionString))
        {
            conn.Open();
            string query = "INSERT INTO Tasks (Login, Text) VALUES (@login, @task)";
            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@task", task);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public static string[] GetTasks(string login)
    {
        List<string> myTasks = new List<string>();
        using (var conn = new MySqlConnection(ConnectionString))
        {
            conn.Open();
            string query = "SELECT Text FROM Tasks WHERE Login = @login ORDER BY Id";
            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) myTasks.Add(reader.GetString("Text"));
                }
            }
        }
        return myTasks.ToArray();
    }

    public static bool RemoveTask(string login, string taskText)
    {
        using (var conn = new MySqlConnection(ConnectionString))
        {
            conn.Open();
            string query = "DELETE FROM Tasks WHERE Login = @login AND Text = @task LIMIT 1";
            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@task", taskText);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }

    public static string TestConnection()
    {
        try
        {
            using (var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                string serverVersion = conn.ServerVersion;
                string query = "SELECT COUNT(*) FROM Users";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return "Подключение к MySQL успешно!\nВерсия сервера: " + serverVersion + "\nПользователей в базе: " + count;
                }
            }
        }
        catch (Exception ex)
        {
            return "ОШИБКА подключения: " + ex.Message;
        }
    }

    public static void ResetDatabase()
    {
        using (var conn = new MySqlConnection(ConnectionString))
        {
            conn.Open();
            // В MySQL безопаснее использовать DELETE, чтобы избежать проблем с внешними ключами (CASCADE)
            string query = "DELETE FROM Tasks; DELETE FROM Users;";
            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
}