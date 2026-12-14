using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practics24.classes
{
    internal class FileUsers
    {
        private readonly string path;

        public FileUsers(string path)
        {
            this.path = path;
        }
        public void Save()
        {
            List<string> lines = new List<string>();
            foreach (User b in User.ListUsers)
            {
                string role = b is Employee ? "employee" : "client";
                lines.Add($"{b.Login};{b.Password};{role};");
            }

            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        public void Load()
        {
            User.ListUsers.Clear();

            if (!File.Exists(path))
            {
                return;
            }

            foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(';');

                if (parts.Length < 2 || string.IsNullOrEmpty(parts[0]))
                {
                    continue;
                }

                if (parts.Length >= 3 && parts[2] == "employee")
                {
                    User.ListUsers.Add(new Employee(parts[0], parts[1]));
                }
                else
                {
                    User.ListUsers.Add(new Client(parts[0], parts[1]));
                }
            }
        }


    }
}

