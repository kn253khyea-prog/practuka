using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using BookApp.Models.Entities;
using BookApp.Services;
using BookApp.View;


namespace BookApp.Views
{
    public partial class MainWindow : Window
    {
        private readonly User currentUser;

        private ObservableCollection<Book> shelf = new ObservableCollection<Book>();

        private BookService bookService = new BookService();

        public MainWindow(User user)
        {
            InitializeComponent();

            currentUser = user;

            LoadBooks();
        }


        private void LoadBooks()
        {
            shelf = bookService.GetBooksByUser(currentUser.Id);

            BooksListBox.ItemsSource = shelf;
        }
        private void BooksListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (BooksListBox.SelectedItem is Book selectedBook)
            {
                SelectedBookCoverTitle.Text = selectedBook.Title?.ToUpper() ?? "КНИГА";
                SelectedBookTitle.Text = selectedBook.Title;

                var converter = new BookApp.Helpers.ValueConverter();
                SelectedBookAuthor.Text = converter.Convert(selectedBook.Authors, typeof(string), null, null).ToString();

                SelectedBookYear.Text = $"{selectedBook.Year} рік";
                SelectedBookGenre.Text = selectedBook.Genre?.Name;
            }
        }
        // Відкриття вікна додавання книги
        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            BookWindow addBookWindow = new BookWindow();

            this.Hide();

            bool? result = addBookWindow.ShowDialog();

            this.Show();

            if (result == true && addBookWindow.newbook != null)
            {
                bookService.AddBook(addBookWindow.newbook, currentUser.Id,addBookWindow.Genretext);

                LoadBooks();
            }
        }
        private void EditBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksListBox.SelectedItem is Book selectedBook)
            {
                MessageBox.Show($"Редагуємо книгу: {selectedBook.Title}");
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть книгу для редагування!", "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksListBox.SelectedItem is Book selectedBook)
            {
                var dialogResult = MessageBox.Show($"Ви впевнені, що хочете видалити книгу \"{selectedBook.Title}\"?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (dialogResult == MessageBoxResult.Yes)
                {
                }
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть книгу для видалення!", "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}