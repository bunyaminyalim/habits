using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Habits.Models
{
    internal class HabitManager
    {
        private List<Habit> habits = new List<Habit>();

        public Habit GetOrCreateHabit(HabitDefinition def)
        {
            var existing = habits.Find(h => h.DefinitionId == def.Id);

            if (existing != null)
            {
                return existing;
            }

            var newHabit = new Habit(def.Name, def.Category, def.PointValue, def.Goal)
            {
                DefinitionId = def.Id
            };
            habits.Add(newHabit);
            return newHabit;
        }

        public void Load(List<Habit> loaded)
        {
            habits = loaded;
        }
        public List<Habit> GetAllHabits()
        {
            return habits;
        }

        public void Remove(Habit habit)
        {
            habits.Remove(habit);
        }
    }
}
