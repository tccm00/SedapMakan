using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SedapMakanIOOP
{
    public class User
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public double WalletBalance { get; set; }

        public User(string name, string email, string role, double wallet)
        {
            Name = name;
            Email = email;
            Role = role;
            WalletBalance = wallet;
        }
    }
}
