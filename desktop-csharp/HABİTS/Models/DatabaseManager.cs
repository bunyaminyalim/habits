using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;
using System.IO;

namespace Habits.Models
{
    public class DatabaseManager
    {
        private string connectionString;

        public DatabaseManager()
        {
            string dbPath = Path.Combine(Directory.GetCurrentDirectory(), "habits.db");
            connectionString = $"Data Source={dbPath}";
            CreateTables();
        }

        private void CreateTables()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string createUsers = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT NOT NULL UNIQUE,
                        Password TEXT NOT NULL,
                        Role TEXT NOT NULL
                    );";

                string createHabitDefinitions = @"
                    CREATE TABLE IF NOT EXISTS HabitDefinitions (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Category TEXT NOT NULL,
                        PointValue INTEGER NOT NULL,
                        Goal INTEGER NOT NULL
                    );";

                string createUserHabitProgress = @"
                    CREATE TABLE IF NOT EXISTS UserHabitProgress (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserId INTEGER NOT NULL,
                        HabitDefinitionId INTEGER NOT NULL,
                        Points INTEGER NOT NULL DEFAULT 0,
                        FOREIGN KEY (UserId) REFERENCES Users(Id),
                        FOREIGN KEY (HabitDefinitionId) REFERENCES HabitDefinitions(Id)
                    );";
                string createTasks = @"
                    CREATE TABLE IF NOT EXISTS Tasks (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserId INTEGER NOT NULL,
                        Title TEXT NOT NULL,
                        DueDate TEXT NOT NULL,
                        RewardPoints INTEGER NOT NULL,
                        IsCompleted INTEGER NOT NULL DEFAULT 0,
                        CompletedAt TEXT,
                        EarnedPoints INTEGER NOT NULL DEFAULT 0,
                        PenaltyPoints INTEGER NOT NULL DEFAULT 0,
                        FOREIGN KEY (UserId) REFERENCES Users(Id)
                    );";

                ExecuteCommand(connection, createTasks);
                ExecuteCommand(connection, createUsers);
                ExecuteCommand(connection, createHabitDefinitions);
                ExecuteCommand(connection, createUserHabitProgress);
            }
        }

        private void ExecuteCommand(SqliteConnection connection, string sql)
        {
            using (var command = connection.CreateCommand())
            {
                command.CommandText = sql;
                command.ExecuteNonQuery();
            }
        }

        public string GetConnectionString()
        {
            return connectionString;
        }
    }
}
