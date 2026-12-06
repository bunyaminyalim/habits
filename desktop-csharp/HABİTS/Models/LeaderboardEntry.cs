using System;
using System.Collections.Generic;
using System.Text;

namespace Habits.Models
{
    public class LeaderboardEntry
    {
        public int Rank { get; set; }
        public string Username { get; set; } = "";
        public int TotalPoints { get; set; }
    }
}
