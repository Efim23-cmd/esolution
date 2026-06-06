using System.Collections.Generic;
using System.Data.SqlClient;
using demo.Features.Users.Models;
using demo.Infrastructure.Data;

namespace demo.Features.Users.Repositories
{
    public class SqlUserRepository : IUserRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public SqlUserRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public User GetByLogin(string login)
        {
            using (var connection = _connectionFactory.Create())
            {
                connection.Open();

                using (var command = new SqlCommand(
                    "SELECT id, login, password, role, is_blocked, failed_attempts FROM Users WHERE login = @login",
                    connection))
                {
                    command.Parameters.AddWithValue("@login", login);

                    using (var reader = command.ExecuteReader())
                    {
                        return reader.Read() ? MapUser(reader) : null;
                    }
                }
            }
        }

        public IReadOnlyList<User> GetAll()
        {
            var users = new List<User>();

            using (var connection = _connectionFactory.Create())
            {
                connection.Open();

                using (var command = new SqlCommand(
                    "SELECT id, login, password, role, is_blocked, failed_attempts FROM Users",
                    connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(MapUser(reader));
                    }
                }
            }

            return users;
        }

        public bool ExistsByLogin(string login, int? excludedUserId = null)
        {
            using (var connection = _connectionFactory.Create())
            {
                connection.Open();

                var query = "SELECT COUNT(1) FROM Users WHERE login = @login";
                if (excludedUserId.HasValue)
                {
                    query += " AND id <> @id";
                }

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@login", login);

                    if (excludedUserId.HasValue)
                    {
                        command.Parameters.AddWithValue("@id", excludedUserId.Value);
                    }

                    return (int)command.ExecuteScalar() > 0;
                }
            }
        }

        public void Add(User user)
        {
            using (var connection = _connectionFactory.Create())
            {
                connection.Open();

                using (var command = new SqlCommand(
                    "INSERT INTO Users (login, password, role, is_blocked, failed_attempts) VALUES (@login, @password, @role, @isBlocked, @failedAttempts)",
                    connection))
                {
                    command.Parameters.AddWithValue("@login", user.Login);
                    command.Parameters.AddWithValue("@password", user.Password);
                    command.Parameters.AddWithValue("@role", user.Role);
                    command.Parameters.AddWithValue("@isBlocked", user.IsBlocked);
                    command.Parameters.AddWithValue("@failedAttempts", user.FailedAttempts);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Update(User user)
        {
            using (var connection = _connectionFactory.Create())
            {
                connection.Open();

                using (var command = new SqlCommand(
                    "UPDATE Users SET login = @login, password = @password, role = @role WHERE id = @id",
                    connection))
                {
                    command.Parameters.AddWithValue("@id", user.Id);
                    command.Parameters.AddWithValue("@login", user.Login);
                    command.Parameters.AddWithValue("@password", user.Password);
                    command.Parameters.AddWithValue("@role", user.Role);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void IncrementFailedAttempts(string login)
        {
            using (var connection = _connectionFactory.Create())
            {
                connection.Open();

                using (var command = new SqlCommand(
                    "UPDATE Users SET failed_attempts = failed_attempts + 1 WHERE login = @login",
                    connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Block(string login)
        {
            using (var connection = _connectionFactory.Create())
            {
                connection.Open();

                using (var command = new SqlCommand(
                    "UPDATE Users SET is_blocked = 1 WHERE login = @login",
                    connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void ResetFailedAttempts(string login)
        {
            using (var connection = _connectionFactory.Create())
            {
                connection.Open();

                using (var command = new SqlCommand(
                    "UPDATE Users SET failed_attempts = 0 WHERE login = @login",
                    connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Unblock(int id)
        {
            using (var connection = _connectionFactory.Create())
            {
                connection.Open();

                using (var command = new SqlCommand(
                    "UPDATE Users SET is_blocked = 0, failed_attempts = 0 WHERE id = @id",
                    connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        private static User MapUser(SqlDataReader reader)
        {
            return new User
            {
                Id = reader.GetInt32(0),
                Login = reader.GetString(1),
                Password = reader.GetString(2),
                Role = reader.GetString(3),
                IsBlocked = reader.GetBoolean(4),
                FailedAttempts = reader.GetInt32(5)
            };
        }
    }
}
