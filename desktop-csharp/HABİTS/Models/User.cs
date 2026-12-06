using System;
using System.Collections.Generic;
using System.Text;

namespace Habits.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Role { get; set; } // "Admin" veya "User"
    }
}
