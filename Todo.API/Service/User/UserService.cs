using Microsoft.AspNetCore.Identity;
using MySql.Data.MySqlClient;
using System.Collections.Concurrent;
using System.Configuration;
using ToDo.API.DTOs;
using ToDo.API.DTOs.User;
using ToDo.API.Models;

namespace ToDo.API.Service.User
{
    public class UserService : IUserService
    {
        private readonly string _connectionString;
        private readonly PasswordHasher<UserItem> _hasher = new();
        public UserService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("TodoDb")!;
        }
        public IEnumerable<UserItem> GetAll()
        {
            var users = new List<UserItem>();
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "select id_users, login, password_hash from users";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                users.Add(new UserItem
                {
                    Id_User = reader.GetInt32("id_users"),
                    Login = reader.GetString("login"),
                    PasswordHash = reader.GetString("password_hash")
                });
            }
            return users;
        }

        public UserItem? Add(CreateUserDto item)
        {
            var newItem = new UserItem { Login = item.Login };
            newItem.PasswordHash = _hasher.HashPassword(newItem, item.Password);

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = """
                insert into users (login, password_hash, id_role)
                select @Login, @Password_Hash, min(id_role)
                from `role`
                where `role` = @Role
                having count(*) = 1
                """;
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Login", newItem.Login);
            cmd.Parameters.AddWithValue("@Password_Hash", newItem.PasswordHash);
            cmd.Parameters.AddWithValue("@Role", item.Role);

            if (cmd.ExecuteNonQuery() == 0)
            {
                return null;
            }
            newItem.Id_User = (int)cmd.LastInsertedId;   
            return newItem;
        }
        public UserItem? Find(int id_user)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "select id_users, login, password_hash from users where id_users = @Id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id_user); 

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new UserItem
                {
                    Id_User = reader.GetInt32("id_users"),
                    Login = reader.GetString("login"),
                    PasswordHash = reader.GetString("password_hash")
                };
            }
            return null;
        }
        public string? FindRole(int userId)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            const string sql = """
                select r.`role`
                from users
                inner join `role` as r on r.id_role = users.id_role
                where users.id_users = @UserId
                """;
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);
            return cmd.ExecuteScalar() as string;
        }

        public UserItem? Login(LoginUserDto item)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "select id_users, login, password_hash from users where login = @Login";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Login", item.Login);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            var user = new UserItem
            {
                Id_User = reader.GetInt32("id_users"),
                Login = reader.GetString("login"),
                PasswordHash = reader.GetString("password_hash")
            };

            if (reader.Read())
            {
                return null;
            }

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, item.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return user;
        }
        public UserItem? Remove(int id_user)
        {
            var existing = Find(id_user);
            if (existing is null) return null;

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "delete from users where id_users = @Id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id_user);
            cmd.ExecuteNonQuery();

            return existing;
        }
        public UserItem? Update(int id_user, UpdateUserDto item)
        {
            var existing = Find(id_user);
            if (existing is null) return null;

            string newLogin = item.Login ?? existing.Login;
            string newPasswordHash = existing.PasswordHash;
            if (!string.IsNullOrEmpty(item.PasswordHash))
            {
                newPasswordHash = _hasher.HashPassword(existing, item.PasswordHash);
            }

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "update users set login = @Login, password_hash = @Password_Hash where id_users = @Id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Login", newLogin);
            cmd.Parameters.AddWithValue("@Password_Hash", newPasswordHash);
            cmd.Parameters.AddWithValue("@Id", id_user);

            cmd.ExecuteNonQuery();

            existing.Login = newLogin;
            existing.PasswordHash = newPasswordHash;
            return existing;
        }
    }
}
