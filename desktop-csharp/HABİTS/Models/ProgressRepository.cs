using Microsoft.Data.Sqlite;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Text;

namespace Habits.Models
{
    public class ProgressRepository
    {
        private string connectionString;

        public ProgressRepository(DatabaseManager dbManager)
        {
            connectionString = dbManager.GetConnectionString();
        }

        public void AddPoints(int userId, int definitionId, int amount)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var update = connection.CreateCommand();
                update.CommandText = "UPDATE UserHabitProgress SET Points = Points + @amount WHERE UserId = @userId AND HabitDefinitionId = @definitionId";
                update.Parameters.AddWithValue("@amount", amount);
                update.Parameters.AddWithValue("@userId", userId);
                update.Parameters.AddWithValue("@definitionId", definitionId);

                int affected = update.ExecuteNonQuery();

                if (affected == 0)
                {
                    var insert = connection.CreateCommand();
                    insert.CommandText = "INSERT INTO UserHabitProgress (UserId, HabitDefinitionId, Points) VALUES (@userId, @definitionId, @amount)";
                    insert.Parameters.AddWithValue("@userId", userId);
                    insert.Parameters.AddWithValue("@definitionId", definitionId);
                    insert.Parameters.AddWithValue("@amount", amount);
                    insert.ExecuteNonQuery();
                }
            }
        }

        public void SubtractPoints(int userId, int definitionId, int amount)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var update = connection.CreateCommand();
                update.CommandText = "UPDATE UserHabitProgress SET Points = MAX(0, Points - @amount) WHERE UserId = @userId AND HabitDefinitionId = @definitionId";
                update.Parameters.AddWithValue("@amount", amount);
                update.Parameters.AddWithValue("@userId", userId);
                update.Parameters.AddWithValue("@definitionId", definitionId);
                update.ExecuteNonQuery();
            }
        }

        public void RemoveHabit(int userId, int definitionId)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var delete = connection.CreateCommand();
                delete.CommandText = "DELETE FROM UserHabitProgress WHERE UserId = @userId AND HabitDefinitionId = @definitionId";
                delete.Parameters.AddWithValue("@userId", userId);
                delete.Parameters.AddWithValue("@definitionId", definitionId);
                delete.ExecuteNonQuery();
            }
        }

        public List<Habit> GetUserProgress(int userId)
        {
            var result = new List<Habit>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = @"
                    SELECT d.Id, d.Name, d.Category, d.PointValue, d.Goal, p.Points
                    FROM UserHabitProgress p
                    JOIN HabitDefinitions d ON d.Id = p.HabitDefinitionId
                    WHERE p.UserId = @userId
                    ORDER BY p.Id";
                command.Parameters.AddWithValue("@userId", userId);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var category = Enum.Parse<Category>(reader.GetString(2));
                        var habit = new Habit(reader.GetString(1), category, reader.GetInt32(3), reader.GetInt32(4))
                        {
                            DefinitionId = reader.GetInt32(0),
                            Points = reader.GetInt32(5)
                        };
                        result.Add(habit);
                    }
                }
            }

            return result;
        }

        public List<LeaderboardEntry> GetLeaderboard()
        {
            var result = new List<LeaderboardEntry>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = @"
                    SELECT u.Username,
                            MAX(0,
                            COALESCE((SELECT SUM(p.Points) FROM UserHabitProgress p WHERE p.UserId = u.Id), 0)
                          + COALESCE((SELECT SUM(t.EarnedPoints - t.PenaltyPoints) FROM Tasks t WHERE t.UserId = u.Id), 0)
                        ) AS Total
                    FROM Users u
                    ORDER BY Total DESC, u.Username";

                using (var reader = command.ExecuteReader())
                {
                    int rank = 1;
                    while (reader.Read())
                    {
                        result.Add(new LeaderboardEntry
                        {
                            Rank = rank++,
                            Username = reader.GetString(0),
                            TotalPoints = reader.GetInt32(1)
                        });
                    }
                }
            }

            return result;
        }
    }
}
