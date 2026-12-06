namespace Habits.Models
{
    public class Habit
    {
        public string Name { get; set; }
        public Category Category { get; set; }
        public int Points { get; set; }
        public int PointValue { get; set; } // Her habit için bir puan değeri ekledik
        public int Goal { get; set; } // Her habit için bir hedef puan ekledik
        public int DefinitionId { get; set; } // HabitDefinition ile ilişkilendirmek için bir ID ekledik
        public Habit(string name, Category category, int pointValue, int goal)
        {
            Name = name;
            Category = category;
            PointValue = pointValue;
            Goal = goal;
            Points = 0;
        }

        public void AddPoint()
        {
            Points += PointValue;
        }

        public override string ToString()
        {
            string status = Points >= Goal ? " ✅ Tamamlandı!" : "";
            return $"{Name} ({Category}) - {Points}/{Goal} puan{status}";
        }

        public void SubtractPoint()
        {
            Points = Math.Max(0, Points - PointValue);
        }
    }
}