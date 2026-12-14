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
            User.File.Load();

            if (!User.ListUsers.Any(u => u.Login == "сотрудник"))
            {
                User.ListUsers.Add(new Employee("сотрудник", "123"));
                User.File.Save();
            }
        }



        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            string name = InputName.Text.Trim();
            string passw = InputPasw.Text.Trim();

            User.File.Load();

            var user = User.ListUsers.FirstOrDefault(u =>
                u.Login == name && u.Password == passw);
            if (name == "сотрудник" && passw == "123")
            {
                new EmployerWindow().Show();
                return;
            }


            if (user != null)
            {
                User.CurrentUser = user;
                user.login();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
            }
        }
        private void SignUpBtn_Click(object sender, RoutedEventArgs e)
        {
            string login = InputName.Text.Trim();
            string password = InputPasw.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните логин и пароль");
                return;
            }

            User.ListUsers.Add(new Client(login, password));
            User.File.Save();
            MessageBox.Show("Аккаунт создан");
        }
    }
}
