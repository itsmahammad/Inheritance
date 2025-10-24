using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance.Models
{
    internal class Admin : User
    {
        public bool IsSuperAdmin;
        public string Section;

        public Admin(string username, string password, bool isSuperAdmin, string section, string email = "") : base(username, password, email)
        {
            if (string.IsNullOrWhiteSpace(section))
            {
                Console.WriteLine("Section cannot be empty.");
            }
            else
            {
                Section = section;
            }

            IsSuperAdmin = isSuperAdmin;
          
        }
        public string GetAdminInfo()
        {
            return $"Username: {Username}\n" +
                   $"Email: {(string.IsNullOrEmpty(Email) ? "N/A" : Email)}\n" +
                   $"Is Super Admin: {IsSuperAdmin}\n" +
                   $"Section: {Section}";
        }
    }
}
