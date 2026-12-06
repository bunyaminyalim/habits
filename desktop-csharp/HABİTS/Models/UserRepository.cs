using Microsoft.Data.Sqlite;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Text;

namespace Habits.Models
{
    public class UserRepository
    {
        private string connectionString;

        public UserRepository(DatabaseManager dbManager)
        {
            connectionString = dbManager.GetConnectionString();
        }

        // Yeni kullanıcı kaydı oluşturur. Başarılıysa true, kullanıcı adı zaten varsa false döner.
        public bool Register(string username, string password, string role)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                // Kullanıcı adı zaten var mı kontrol et
                var checkCommand = connection.CreateCommand();
                checkCommand.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = @username";
                checkCommand.Parameters.AddWithValue("@username", username);
                long existingCount = (long)checkCommand.ExecuteScalar();

                if (existingCount > 0)
                {
                    return false; // zaten kayıtlı
                }

                var insertCommand = connection.CreateCommand();
                insertCommand.CommandText = "INSERT INTO Users (Username, Password, Role) VALUES (@username, @password, @role)";
                insertCommand.Parameters.AddWithValue("@username", username);
                insertCommand.Parameters.AddWithValue("@password", password);
                insertCommand.Parameters.AddWithValue("@role", role);
                insertCommand.ExecuteNonQuery();

                return true;
            }
        }

        // Giriş kontrolü yapar. Başarılıysa User nesnesi, değilse null döner.
        public User Login(string username, string password)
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

            return null; // kullanıcı bulunamadı veya şifre yanlış
        }
        public long GetUserCount()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT COUNT(*) FROM Users";
                return (long)command.ExecuteScalar();
            }
        }
    }
}
