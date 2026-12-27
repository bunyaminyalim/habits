using Habits.Interfaces;
using System;

namespace Habits.Models
{
    public class TodoItem : Activity, IPenalizable
    {
        public int Id { get; internal set; }
        public DateTime DueDate { get; private set; }
        public bool IsCompleted { get; private set; }
        public DateTime? CompletedAt { get; private set; }

        public TodoItem(string title, DateTime dueDate, int rewardPoints) : base(title, rewardPoints)
        {
            DueDate = dueDate;
            IsCompleted = false;
            CompletedAt = null;
        }

        public bool IsOverdue
        {
            get
            {
                if (IsCompleted)
                {
                    return false;
                }

                return DateTime.Now > DueDate;
            }
        }

        public override int Complete()
        {
            if (IsCompleted)
            {
                return 0;
            }

            IsCompleted = true;
            CompletedAt = DateTime.Now;

            if (CompletedAt <= DueDate)
            {
                return RewardPoints;
            }

            return 0;
        }

        public int GetPenalty()
        {
            if (IsOverdue)
            {
                return RewardPoints;
            }

            return 0;
        }

        public override bool CanBeDeleted
        {
            get
            {
                if (IsOverdue)
                {
                    return false;
                }

                return true;
            }
        }

        // Veritabanından okunan durumu geri yükler, sadece bu proje içinden çağrılabilir
        internal void RestoreState(bool isCompleted, DateTime? completedAt)
        {
            IsCompleted = isCompleted;
            CompletedAt = completedAt;
        }

        public override string ToString()
        {
            string prefix = "";

            if (IsCompleted)
            {
                prefix = "✅ ";
            }
            else if (IsOverdue)
            {
                prefix = "⚠ ";
            }

            return $"{prefix}{Title} (son: {DueDate:dd.MM.yyyy HH:mm}) - {RewardPoints} puan";
        }
    }
}