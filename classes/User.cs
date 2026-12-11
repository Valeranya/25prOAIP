using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practics24.classes
{
    internal abstract class User
    {
        public string Name { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }

        public abstract void login();
        public void logout()
        {

        }
    }
}
