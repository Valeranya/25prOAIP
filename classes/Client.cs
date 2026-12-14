using System;
using System.Windows;

namespace Practics24.classes
{
    internal class Client : User
    {
        public Client(string login, string password)
        {
            Login = login;
            Password = password;
        }

        public override void login()
        {
            new ClientWindow().Show();
        }
    }
}