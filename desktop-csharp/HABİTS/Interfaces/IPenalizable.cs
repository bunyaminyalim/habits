using System;
using System.Collections.Generic;
using System.Text;

namespace Habits.Interfaces
{
    public interface IPenalizable
    {
        bool IsOverdue { get; }
        int GetPenalty();
    }
}
