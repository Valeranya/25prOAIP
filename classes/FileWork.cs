using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Practics24.classes
{
    internal class FileWork
    {
        private readonly string path;

        public FileWork(string path)
        {
            this.path = path;
        }
        public void Load()
        {
            BooksList.ListBooks.Clear();

            if (!File.Exists(path))
            {
                return;
            }

            foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
            {
                string[] parts = line.Split(';');
                if (parts.Length >= 4)
                {
                    BooksList.ListBooks.Add(new Book(parts[0], parts[1], parts[2], parts[3]));
                }
            }
        }

        

        public void Save()
        {
            List<string> lines = new List<string>();
            foreach (Book b in BooksList.ListBooks)
            {
                lines.Add($"{b.Tittle};{b.Description};{b.Author};{b.ImageBook}");
            }

            File.WriteAllLines(path, lines, Encoding.UTF8);
        }
    }
}
