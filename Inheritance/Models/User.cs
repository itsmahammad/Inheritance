using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance.Models
{
    internal class User
    {
        public string Username;
        public string Password;
        public string Email;

        public User(string username, string password, string email="")
        {
            Username = username;
            Password = password;
            Email = email;
        }
        public static bool ValidateUsername(string u)
        {
            if (u.Length > 6 && !string.IsNullOrWhiteSpace(u))
            {
                return true;
            }
            return false;
        }
       public static bool ValidatePassword(string p)
        {
            bool hasUpper = false;
            bool hasDigit = false;

            foreach(char c in p)
            {
                if (string.IsNullOrWhiteSpace(p))
                    return false;
                if (char.IsUpper(c))
                    hasUpper = true;
                if (char.IsDigit(c))
                    hasDigit = true;
            }
            return hasUpper && hasDigit;
        }
        public static bool ValidateEmail(string e)
        {
            if (e.Contains("@") && char.IsLetterOrDigit(e[0]) && char.IsLetterOrDigit(e[e.Length - 1]) && !string.IsNullOrWhiteSpace(e))
            {
                return true;
            }
            return false;
        }
    }
}
