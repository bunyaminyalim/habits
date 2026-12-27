using Habits.Interfaces;
using Habits.Models;
using Microsoft.Data.Sqlite;

namespace Habits.Data
{
    public class UserRepository : IUserRepository
    {
        private string connectionString;

        public UserRepository(DatabaseManager dbManager)
        {
            connectionString = dbManager.GetConnectionString();
        }

        public User? Register(string username, string password)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var checkCommand = connection.CreateCommand();
                checkCommand.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = @username";
                checkCommand.Parameters.AddWithValue("@username", username);
                long existingCount = (long)checkCommand.ExecuteScalar()!;

                if (existingCount > 0)
                {
                    return null;
                }

                var countCommand = connection.CreateCommand();
                countCommand.CommandText = "SELECT COUNT(*) FROM Users";
                long userCount = (long)countCommand.ExecuteScalar()!;

                string role = "User";
                if (userCount == 0)
                {
                    role = "Admin";
                }

                var insertCommand = connection.CreateCommand();
                insertCommand.CommandText = @"
                    INSERT INTO Users (Username, Password, Role) VALUES (@username, @password, @role);
                    SELECT last_insert_rowid();";
                insertCommand.Parameters.AddWithValue("@username", username);
                insertCommand.Parameters.AddWithValue("@password", password);
                insertCommand.Parameters.AddWithValue("@role", role);
                int id = Convert.ToInt32(insertCommand.ExecuteScalar());

                return new User { Id = id, Username = username, Role = role };
            }
        }

        public User? Login(string username, string password)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, Username, Role FROM Users WHERE Username = @username AND Password = @password";
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@password", password);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            Id = reader.GetInt32(0),
                            Username = reader.GetString(1),
                            Role = reader.GetString(2)
                        };
                    }
                }
            }

            return null;
        }
    }
}