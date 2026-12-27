using System;
using System.Collections.Generic;
using System.Text;
using Habits.Models;

namespace Habits.Interfaces
{
    public interface ITodoRepository
    {
        void Add(int userId, TodoItem item);
        List<TodoItem> GetByUser(int userId);
        int Complete(int userId, int taskId);
        bool Delete(int userId, int taskId);
        int ApplyOverduePenalties();
    }
}
