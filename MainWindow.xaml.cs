using Practics24.classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Practics24
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            departament d = new departament();
            Book b = new Book("2", "e", "de", "de");
            List<User> users = new List<User>();
            users.Add(new Employer());
            users.Add(new Client());
        }


        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            string Name = InputName.Text;
            string Passw = InputPasw.Text;

            switch (Passw) {
                case "123":
                    if (Name == "сотрудник") {
                        new EmployerWindow().Show();
                    }
                    else
                    {
                        InputPasw.Text = "Неверный пароль(123)";
                    }
                    break;
                case "456":
                    if(Name == "пользователь")
                    {
                        new ClientWindow().Show();
                    }
                    else
                    {
                        InputPasw.Text = "Неверный пароль(456)";

                    }
                    break;
            }
        }
    }
}
