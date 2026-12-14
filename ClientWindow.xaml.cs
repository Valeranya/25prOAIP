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
    /// Логика взаимодействия для ClientWindow.xaml
    /// </summary>
    public partial class ClientWindow : Window
    {
        public ClientWindow()
        {

            InitializeComponent();
            BooksList.File.Load();
            TextBlock Namelabel = new TextBlock();
            Namelabel.Text = "Перечень книг:";
            Namelabel.FontSize = 16;
            Namelabel.FontWeight = FontWeights.DemiBold;
            Brush brush = new SolidColorBrush(Color.FromRgb(0x1B, 0x2A, 0x3D));
            Namelabel.Foreground = brush;
            Namelabel.VerticalAlignment = VerticalAlignment.Top;
            ClientBook.Children.Add(Namelabel);
            renderBook();
          
        }

        public void renderBook()
        {

            int l = BooksList.ListBooks.Count;

            for (int i = 0; i < l; i++)
            {
                TextBlock Tittle = new TextBlock();
                Tittle.FontSize = 16;
                Tittle.Margin = new Thickness(0, 5, 0, 2);
                Tittle.Text = BooksList.ListBooks[i].Tittle;
                
                TextBlock Author = new TextBlock();
                Author.FontSize = 16;
                Author.Margin = new Thickness(0, 0, 0, 10);
                Author.Text = BooksList.ListBooks[i].Author;

                
                
                ClientBook.Children.Add(Tittle);
                ClientBook.Children.Add(Author);
            }
           
        }

        private void Onload_Click(object sender, RoutedEventArgs e)
        {
            renderBook();
        }

        private void RedactPassw_Click(object sender, RoutedEventArgs e)
        {
            new RedactPassword().Show();
        }
    }
}
