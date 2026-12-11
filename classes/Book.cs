using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practics24.classes
{
    internal class Book
    {
        
        public string Tittle { get; private set; }
        public string Description { get; private set; }
        public string Author{ get; private set; }

        public string ImageBook { get; private set; }

        public Book(string tittle, string description, string author, string imageBook)
        {
            Tittle = tittle;
            Description = description;
            Author = author;
            ImageBook = imageBook;
        }

        
    }
}
