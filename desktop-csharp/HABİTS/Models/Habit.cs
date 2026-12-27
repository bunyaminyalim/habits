using System;

namespace Habits.Models
{
    public class Habit : Activity
    {
        public Category Category { get; private set; }
        public int Goal { get; private set; }
        public int Points { get; private set; }
        public int DefinitionId { get; internal set; }

        public string Name
        {
            get { return Title; }
        }

        public int PointValue
        {
            get { return RewardPoints; }
        }

        public Habit(string name, Category category, int pointValue, int goal) : base(name, pointValue)
        {
            if (goal <= 0)
            {
                throw new ArgumentException("Hedef 0'dan büyük olmalı.");
            }

            Category = category;
            Goal = goal;
            Points = 0;
        }

        public void AddPoint()
        {
            Points += PointValue;
        }

        public void SubtractPoint()
        {
            Points = Math.Max(0, Points - PointValue);
        }

        public override int Complete()
        {
            AddPoint();
            return PointValue;
        }

        // Veritabanından okunan puanı geri yükler, sadece bu proje içinden çağrılabilir
        internal void RestorePoints(int points)
        {
            Points = points;
        }

        public override string ToString()
        {
            string status = "";
            if (Points >= Goal)
            {
                status = " ✅ Tamamlandı!";
            }

            return $"{Name} ({Category}) - {Points}/{Goal} puan{status}";
        }
    }
}