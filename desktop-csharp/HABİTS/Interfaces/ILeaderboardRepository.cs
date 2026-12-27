using Habits.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Habits.Interfaces
{
    public interface ILeaderboardRepository
    {
        List<LeaderboardEntry> GetLeaderboard();
    }
}
