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
    /// Логика взаимодействия для EmployerWindow.xaml
    /// </summary>
    public partial class EmployerWindow : Window
    {
    
        public EmployerWindow()
        {
            InitializeComponent();
            BooksList.File.Load();
            EmployerBook.ItemsSource = BooksList.ListBooks;
        }

        public void renderBook()
        {

        }
        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            new AddBooksWindow().Show();
        }

        private void Onload_Click(object sender, RoutedEventArgs e)
        {
            renderBook();
        }


        private void EmployerBook_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void RedactBook_Click(object sender, RoutedEventArgs e)
        {
            var item = EmployerBook.SelectedItem as Book;
            if (item != null)
            {
                BooksList.ListBooks.Remove(item);

                new AddBooksWindow().Show();
            }
        }

        private void SafeChanges_Click(object sender, RoutedEventArgs e)
        {
            BooksList.File.Save();
            MessageBox.Show("Изменения сохранены");
        }
    }
}
