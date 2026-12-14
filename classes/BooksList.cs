using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace Practics24.classes
{
    internal static class BooksList
    {
        
        public static ObservableCollection<Book> ListBooks = new ObservableCollection<Book>();
        public static FileWork File = new FileWork("books.txt");
    }
}
