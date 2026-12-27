using System;
using System.Collections.Generic;
using System.Text;
using Habits.Models;

namespace Habits.Interfaces
{
    public interface IUserRepository
    {
        User? Register(string username, string password);
        User? Login(string username, string password);
    }
}
