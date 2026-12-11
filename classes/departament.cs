using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practics24.classes
{
    internal class departament
    {
       public string Name { get; set; }
        public string Address { get; set; }

        public List<Book> books { get; private set; }

        public  void Departament( string name, string address) 
        { 
            Name = name;
            Address = address;
            books = new List<Book>();
        }
    }
}
