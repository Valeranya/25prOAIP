using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practics24.classes
{
    internal class Employer:User
    {
        public override void login()
        {
            new EmployerWindow().Show();
        }
    }
}
