using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practics24.classes
{
    internal class Employee : User
    {
        public Employee(string login, string password)
        {
            Login = login;
            Password = password;
        }

        public override void login()
        {
            new EmployerWindow().Show();
        }
    }
}

