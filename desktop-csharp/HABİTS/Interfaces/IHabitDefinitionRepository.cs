using System;
using System.Collections.Generic;
using System.Text;
using Habits.Models;

namespace Habits.Interfaces
{
    public interface IHabitDefinitionRepository
    {
        void SeedIfEmpty(Dictionary<Category, List<HabitDefinition>> defaults);
        List<HabitDefinition> GetByCategory(Category category);
    }
}
