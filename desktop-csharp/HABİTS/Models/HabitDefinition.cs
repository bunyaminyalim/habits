using System;
using System.Collections.Generic;
using System.Text;

namespace Habits.Models
{
    public class HabitDefinition
    {
        public int Id { get; set; }
        public Category Category { get; set; }
        public string Name { get; set; }
        public int PointValue { get; set; }
        public int Goal { get; set; }

        public HabitDefinition(string name, int pointValue, int goal)
        {
            Name = name;
            PointValue = pointValue;
            Goal = goal;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
