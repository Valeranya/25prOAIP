using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Practics24.classes
{
    internal abstract class User
    {
        public string Login { get; set; }
        public string Password { get; set; }

        public static User CurrentUser { get; set; }

        public abstract void login();

        public static ObservableCollection<User> ListUsers = new ObservableCollection<User>();
        public static FileUsers File = new FileUsers("Users.txt");
        public void logout()
        {

        }
    }
}
