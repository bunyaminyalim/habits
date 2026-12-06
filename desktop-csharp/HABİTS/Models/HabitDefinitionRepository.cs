using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;

namespace Habits.Models
{
    public class HabitDefinitionRepository
    {
        private string connectionString;

        public HabitDefinitionRepository(DatabaseManager dbManager)
        {
            connectionString = dbManager.GetConnectionString();
        }

        public void SeedIfEmpty(Dictionary<Category, List<HabitDefinition>> defaults)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                
                var countCommand = connection.CreateCommand();
                countCommand.CommandText = "SELECT COUNT(*) FROM HabitDefinitions";
                var count = (long)countCommand.ExecuteScalar();
                if (count > 0) return;

                using (var transaction = connection.BeginTransaction())
                {
                    foreach (var pair in defaults)
                    {
                        foreach (var def in pair.Value)
                        {
                            var insert = connection.CreateCommand();
                            insert.Transaction = transaction;
                            insert.CommandText = "INSERT INTO HabitDefinitions (Category, Name, PointValue, Goal) VALUES (@category, @name, @pointValue, @goal)";
                            insert.Parameters.AddWithValue("@name", def.Name);
                            insert.Parameters.AddWithValue("@category", pair.Key.ToString());
                            insert.Parameters.AddWithValue("@pointValue", def.PointValue);
                            insert.Parameters.AddWithValue("@goal", def.Goal);
                            insert.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                }
            
            }
        }

        public List<HabitDefinition> GetByCategory(Category category)
        {
            var result = new List<HabitDefinition>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, Name, PointValue, Goal FROM HabitDefinitions WHERE Category = @category";
                command.Parameters.AddWithValue("@category", category.ToString());

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new HabitDefinition(
                            reader.GetString(1),
                            reader.GetInt32(2),
                            reader.GetInt32(3)
                        )
                        { Id = reader.GetInt32(0), Category = category });
                    }
                }
            }
            return result;
        }
    }
}
