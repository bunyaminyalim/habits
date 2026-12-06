using System;
using System.Collections.Generic;
using System.Text;

namespace Habits.Models
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime DueDate { get; set; }
        public int RewardPoints { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }

        public TodoItem(string title, DateTime dueDate, int rewardPoints)
        {
            Title = title;
            DueDate = dueDate;
            RewardPoints = rewardPoints;
            IsCompleted = false;
            CompletedAt = null;
        }
        public bool IsOverdue => !IsCompleted && DateTime.Now > DueDate;

        public int Complete()
        {
            if (IsCompleted) return 0;

            IsCompleted = true;
            CompletedAt = DateTime.Now;

            return CompletedAt <= DueDate ? RewardPoints : 0;
        }

        public int GetPenalty()
        {
            if (IsOverdue)
            {
                return RewardPoints;
            }

            return 0;
        }

        public bool CanBeDeleted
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

        public override string ToString()
        {
            string prefix = IsCompleted ? "✅ " : IsOverdue ? "⚠ " : "";
            return $"{prefix}{Title} (son: {DueDate:dd.MM.yyyy HH:mm}) - {RewardPoints} puan";
        }

        /*public bool IsOverdue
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
        
        public int Complete()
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
        }*/
    }
}
