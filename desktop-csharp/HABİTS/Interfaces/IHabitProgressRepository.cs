using Habits.Models;

namespace Habits.Interfaces
{
    public interface IHabitProgressRepository
    {
        List<Habit> GetUserProgress(int userId);
        void AddPoint(int userId, int definitionId);
        void SubtractPoint(int userId, int definitionId);
        void RemoveHabit(int userId, int definitionId);
    }
}