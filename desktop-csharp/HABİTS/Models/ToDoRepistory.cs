using System.Globalization;
using Microsoft.Data.Sqlite;

namespace Habits.Models
{
    public class TodoRepository
    {
        private const string DateFormat = "yyyy-MM-dd HH:mm:ss";
        private const string SelectColumns = "Id, Title, DueDate, RewardPoints, IsCompleted, CompletedAt";

        private string connectionString;

        public TodoRepository(DatabaseManager dbManager)
        {
            connectionString = dbManager.GetConnectionString();
        }

        // Yeni görevi ekler ve veritabanının verdiği numarayı item.Id'ye yazar
        public void Add(int userId, TodoItem item)
        {
            if (string.IsNullOrWhiteSpace(item.Title))
            {
                throw new ArgumentException("Görev başlığı boş olamaz.");
            }

            if (item.RewardPoints <= 0)
            {
                throw new ArgumentException("Görev puanı 0'dan büyük olmalı.");
            }

            if (item.DueDate <= DateTime.Now)
            {
                throw new ArgumentException("Son tarih geçmişte olamaz.");
            }

            item.Title = item.Title.Trim();

            using (var connection = OpenConnection())
            {
                var insert = connection.CreateCommand();
                insert.CommandText = @"
                    INSERT INTO Tasks (UserId, Title, DueDate, RewardPoints)
                    VALUES (@userId, @title, @dueDate, @reward);
                    SELECT last_insert_rowid();";
                insert.Parameters.AddWithValue("@userId", userId);
                insert.Parameters.AddWithValue("@title", item.Title);
                insert.Parameters.AddWithValue("@dueDate", ToDb(item.DueDate));
                insert.Parameters.AddWithValue("@reward", item.RewardPoints);

                item.Id = Convert.ToInt32(insert.ExecuteScalar());
            }
        }

        // Kullanıcının görevleri: önce tamamlanmamışlar, en yakın son tarih en üstte
        public List<TodoItem> GetByUser(int userId)
        {
            var result = new List<TodoItem>();

            using (var connection = OpenConnection())
            {
                var command = connection.CreateCommand();
                command.CommandText = "SELECT " + SelectColumns +
                    " FROM Tasks WHERE UserId = @userId ORDER BY IsCompleted, DueDate";
                command.Parameters.AddWithValue("@userId", userId);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(ReadItem(reader));
                    }
                }
            }

            return result;
        }

        // Görevi tamamlar ve kazanılan puanı döndürür. Görev yoksa ya da zaten tamamsa 0 döner.
        public int Complete(int userId, int taskId)
        {
            using (var connection = OpenConnection())
            using (var transaction = connection.BeginTransaction())
            {
                TodoItem? item = FindById(connection, transaction, userId, taskId);

                if (item == null)
                {
                    return 0;
                }
                
                int earned = item.Complete();

                var update = connection.CreateCommand();
                update.Transaction = transaction;
                update.CommandText = @"
                    UPDATE Tasks
                    SET IsCompleted = 1, CompletedAt = @completedAt, EarnedPoints = @earned
                    WHERE Id = @taskId AND UserId = @userId AND IsCompleted = 0";
                update.Parameters.AddWithValue("@completedAt", ToDb(item.CompletedAt.GetValueOrDefault()));
                update.Parameters.AddWithValue("@earned", earned);
                update.Parameters.AddWithValue("@taskId", taskId);
                update.Parameters.AddWithValue("@userId", userId);

                int changed = update.ExecuteNonQuery();

                if (changed == 0)
                {
                    // Başka biri bu görevi önce tamamlamış, puan verme
                    return 0;
                }

                transaction.Commit();
                return earned;
            }
        }

        // Görev silindiyse true, bulunamadıysa false döner
        public bool Delete(int userId, int taskId)
        {
            using (var connection = OpenConnection())
            {
                TodoItem? item = FindById(connection, null, userId, taskId);

                if (item == null || !item.CanBeDeleted)
                {
                    return false;
                }

                var delete = connection.CreateCommand();
                delete.CommandText = "DELETE FROM Tasks WHERE Id = @taskId AND UserId = @userId";
                delete.Parameters.AddWithValue("@taskId", taskId);
                delete.Parameters.AddWithValue("@userId", userId);

                return delete.ExecuteNonQuery() > 0;
            }
        }

        public int ApplyOverduePenalties()
        {
            var overdue = new List<TodoItem>();

            using (var connection = OpenConnection())
            {
                var select = connection.CreateCommand();
                select.CommandText = "SELECT " + SelectColumns +
                    " FROM Tasks WHERE IsCompleted = 0 AND PenaltyPoints = 0";

                using (var reader = select.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        TodoItem item = ReadItem(reader);

                        if (item.IsOverdue)
                        {
                            overdue.Add(item);
                        }
                    }
                }

                int applied = 0;

                foreach (var late in overdue)
                {
                    var update = connection.CreateCommand();
                    update.CommandText = @"
                UPDATE Tasks
                SET PenaltyPoints = @penalty
                WHERE Id = @taskId AND IsCompleted = 0 AND PenaltyPoints = 0";
                    update.Parameters.AddWithValue("@penalty", late.GetPenalty());
                    update.Parameters.AddWithValue("@taskId", late.Id);

                    applied += update.ExecuteNonQuery();
                }

                return applied;
            }
        }

        private TodoItem? FindById(SqliteConnection connection, SqliteTransaction? transaction, int userId, int taskId)
        {
            var select = connection.CreateCommand();
            select.Transaction = transaction;
            select.CommandText = "SELECT " + SelectColumns +
                " FROM Tasks WHERE Id = @taskId AND UserId = @userId";
            select.Parameters.AddWithValue("@taskId", taskId);
            select.Parameters.AddWithValue("@userId", userId);

            using (var reader = select.ExecuteReader())
            {
                if (reader.Read())
                {
                    return ReadItem(reader);
                }
            }

            return null;
        }

        private TodoItem ReadItem(SqliteDataReader reader)
        {
            var item = new TodoItem(
                reader.GetString(1),
                FromDb(reader.GetString(2)),
                reader.GetInt32(3));

            item.Id = reader.GetInt32(0);
            item.IsCompleted = reader.GetInt32(4) == 1;

            if (!reader.IsDBNull(5))
            {
                item.CompletedAt = FromDb(reader.GetString(5));
            }

            return item;
        }

        private SqliteConnection OpenConnection()
        {
            var connection = new SqliteConnection(connectionString);
            connection.Open();
            return connection;
        }

        private string ToDb(DateTime value)
        {
            return value.ToString(DateFormat, CultureInfo.InvariantCulture);
        }

        private DateTime FromDb(string text)
        {
            return DateTime.ParseExact(text, DateFormat, CultureInfo.InvariantCulture);
        }
    }
}