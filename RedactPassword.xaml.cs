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
using System.Windows.Shapes;

namespace Practics24
{
    /// <summary>
    /// Логика взаимодействия для RedactPassword.xaml
    /// </summary>
    public partial class RedactPassword : Window
    {
        public RedactPassword()
        {
            InitializeComponent();
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string oldPassword = OldPasswordBox.Password;
            string newPassword = NewPasswordBox.Password;


            if (oldPassword != User.CurrentUser.Password)
            {
                MessageBox.Show("Старый пароль указан неверно.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("Введите новый пароль.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (newPassword == oldPassword)
            {
                MessageBox.Show("Новый пароль совпадает со старым.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }


            User.CurrentUser.Password = newPassword;
            User.File.Save();

            MessageBox.Show("Пароль изменён.", "Готово",
                MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
    }
}
