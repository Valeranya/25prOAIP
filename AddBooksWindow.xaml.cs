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
    /// Логика взаимодействия для AddBooksWindow.xaml
    /// </summary>
    public partial class AddBooksWindow : Window
    {
        public AddBooksWindow()
        {
            InitializeComponent();
           
        }

        private void AddBookInWindow_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("книга добавлена");
            string InputTittle = InputNewBookTittle.Text;
            string InputDescr = InputNewBookDescr.Text;
            string InputAuthor = InputNewBookAuthor.Text;
            string InputImage = InputNewBookImageBook.Text;

            Book newbook = new Book(InputTittle, InputDescr, InputAuthor, InputImage);
            BooksList.ListBooks.Add(newbook);
        }


    }
}
