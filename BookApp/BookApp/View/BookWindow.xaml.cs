using BookApp.Models.Entities;
using BookApp.Models.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace BookApp.View
{

    public partial class BookWindow : Window
    {
        public Book newbook { get; private set; }
        public string Genretext { get; private set; }=string.Empty;
        public BookWindow()
        {
            InitializeComponent();
        }
       
        private void exiteButton_Click(Object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void SaveBookButton_Click(object sender, RoutedEventArgs e)
        {
            string title = TitleTextBox.Text.Trim();
            string author = AuthorTextBox.Text.Trim();
            string isbn = IsbnTextBox.Text.Trim();
            string status = GetComboBoxText(StatusComboBox);
            Genretext = Genres.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Введіть назву книги.");
                return;
            }

            if (string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show("Введіть автора книги.");
                return;
            }
            if (string.IsNullOrWhiteSpace(Genretext))
            {
                MessageBox.Show("Введіть жанри книги.");
                return;
            }

            int year = 0;

            if (!string.IsNullOrWhiteSpace(YearTextBox.Text))
            {
                if (!int.TryParse(YearTextBox.Text, out year))
                {
                    MessageBox.Show("Рік видання має бути числом.");
                    return;
                }
            }

            int pages = 0;

            if (!string.IsNullOrWhiteSpace(PagesTextBox.Text))
            {
                if (!int.TryParse(PagesTextBox.Text, out pages))
                {
                    MessageBox.Show("Кількість сторінок має бути числом.");
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(status))
            {
                MessageBox.Show("Оберіть статус читання.");
                return;
            }

          
            newbook = new Book
            {
                Title = title,
               // Authors = author,
                Year = year,
                PageCount = pages,
                ISBN = isbn,
                ReadingStatus = ReadingStatus.Planned,
                AddedDate = DateTime.Now,
                
            };

            DialogResult = true;
            Close();
        }

        // Допоміжний метод для отримання тексту з ComboBox
        private string GetComboBoxText(ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                return selectedItem.Content?.ToString() ?? "";
            }

            return comboBox.Text;
        }

       
    }
}
